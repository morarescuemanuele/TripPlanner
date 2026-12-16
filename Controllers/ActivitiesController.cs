using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using TripPlanner.Data;
using TripPlanner.Models;
using TripPlanner.Services;
using TripPlanner.Helpers;

namespace TripPlanner.Controllers
{
    [Authorize]
    public class ActivitiesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly ITripAccessService _access;

        private readonly IMediaStorageService _media;

        public ActivitiesController(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager,
            ITripAccessService access,
            IMediaStorageService media)
        {
            _db = db;
            _userManager = userManager;
            _access = access;
            _media = media;
        }

        [HttpGet]
        public async Task<IActionResult> New(int tripId)
        {
            Trip? trip = await _db.Trips.FindAsync(tripId);

            if (trip == null)
            {
                return NotFound();
            }

            if (!await _access.IsOrganizerAsync(trip.Id, _userManager.GetUserId(User)))
            {
                TempData["ErrorMessage"] = "Doar organizatorul poate adăuga activități.";
                return RedirectToAction("Show", "Trips", new { id = tripId });
            }

            var activity = new Activity
            {
                TripId = tripId,
                StartDate = trip.StartDate,
                EndDate = trip.StartDate.AddHours(1)
            };
            return View(activity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(60 * 1024 * 1024)]
        public async Task<IActionResult> New(Activity activity, IFormFile? imageFile, IFormFile? videoFile, string? videoUrl)
        {
            Trip? trip = await _db.Trips.FindAsync(activity.TripId);

            if (trip == null)
            {
                return NotFound();
            }

            if (!await _access.IsOrganizerAsync(trip.Id, _userManager.GetUserId(User)))
            {
                TempData["ErrorMessage"] = "Doar organizatorul poate adăuga activități.";
                return RedirectToAction("Show", "Trips", new { id = activity.TripId });
            }

            if (activity.StartDate.Date < trip.StartDate.Date || activity.EndDate.Date > trip.EndDate.Date)
            {
                ModelState.AddModelError(nameof(Activity.StartDate),
                    $"Activitatea trebuie să fie în perioada călătoriei (" +
                    $"{trip.StartDate.Date.ToString("dd.MM.yyyy")} - {trip.EndDate.Date.ToString("dd.MM.yyyy")})");
            }

            string? embedUrl = null;

            if (imageFile == null && videoFile == null && string.IsNullOrWhiteSpace(videoUrl))
            {
                ModelState.AddModelError("imageFile", "Adaugă o imagine, un video sau un link video.");
            }
            if (imageFile != null)
            {
                string? error = _media.Validate(imageFile, MediaFileKind.Image);
                if (error != null)
                {
                    ModelState.AddModelError("imageFile", error);
                }
            }
            if (videoFile != null)
            {
                string? error = _media.Validate(videoFile, MediaFileKind.Video);
                if (error != null)
                {
                    ModelState.AddModelError("videoFile", error);
                }
            }
            if (!string.IsNullOrWhiteSpace(videoUrl) && !VideoEmbedHelper.TryGetEmbedUrl(videoUrl, out embedUrl))
            {
                ModelState.AddModelError("videoUrl", "Link invalid. Sunt acceptate doar YouTube și Vimeo.");
            }

            if (ModelState.IsValid)
            {
                activity.CreatedAt = DateTime.Now;
                activity.UpdatedAt = DateTime.Now;
                activity.Media = new List<ActivityMedia>();
                if (imageFile != null)
                {
                    string path = await _media.SaveAsync(imageFile, activity.TripId);
                    activity.Media.Add(new ActivityMedia { Type = ActivityMediaType.Image, FilePath = path });
                }
                if (videoFile != null)
                {
                    string path = await _media.SaveAsync(videoFile, activity.TripId);
                    activity.Media.Add(new ActivityMedia { Type = ActivityMediaType.UploadedVideo, FilePath = path });
                }
                if (embedUrl != null)
                {
                    activity.Media.Add(new ActivityMedia { Type = ActivityMediaType.Embed, EmbedUrl = embedUrl });
                }
                _db.Activities.Add(activity);
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Activitatea a fost adăugată.";
                return RedirectToAction("Show", "Trips", new { id = activity.TripId });
            }

            return View(activity);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Activity? activity = await _db.Activities
                .Include(a => a.Media)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (activity == null)
            {
                return NotFound();
            }

            if (!await _access.IsOrganizerAsync(activity.TripId, _userManager.GetUserId(User)))
            {
                TempData["ErrorMessage"] = "Doar organizatorul poate edita activități.";
                return RedirectToAction("Show", "Trips", new { id = activity.TripId });
            }

            return View(activity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(60 * 1024 * 1024)]
        public async Task<IActionResult> Edit(int id, Activity requestActivity, IFormFile? imageFile, IFormFile? videoFile, string? videoUrl)
        {
            Activity? activity = await _db.Activities.FindAsync(id);

            if (activity == null)
            {
                return NotFound();
            }

            Trip? trip = await _db.Trips.FindAsync(activity.TripId);

            string? embedUrl = null;

            if (imageFile != null)
            {
                string? error = _media.Validate(imageFile, MediaFileKind.Image);
                if (error != null)
                {
                    ModelState.AddModelError("imageFile", error);
                }
            }
            if (videoFile != null)
            {
                string? error = _media.Validate(videoFile, MediaFileKind.Video);
                if (error != null)
                {
                    ModelState.AddModelError("videoFile", error);
                }
            }
            if (!string.IsNullOrWhiteSpace(videoUrl) && !VideoEmbedHelper.TryGetEmbedUrl(videoUrl, out embedUrl))
            {
                ModelState.AddModelError("videoUrl", "Link invalid. Sunt acceptate doar YouTube și Vimeo.");
            }

            bool hasMedia = imageFile != null || videoFile != null || await _db.ActivityMedia.AnyAsync(m => m.ActivityId == id && (m.Type == ActivityMediaType.Image || m.Type == ActivityMediaType.UploadedVideo));
            if (!hasMedia && string.IsNullOrWhiteSpace(videoUrl))
            {
                ModelState.AddModelError("videoUrl", "Activitatea trebuie să aibă o imagine, un video sau un link video.");
            }

            if (!await _access.IsOrganizerAsync(activity.TripId, _userManager.GetUserId(User)))
            {
                TempData["ErrorMessage"] = "Doar organizatorul poate edita activități.";
                return RedirectToAction("Show", "Trips", new { id = activity.TripId });
            }

            if (trip == null)
            {
                return NotFound();
            }

            if (requestActivity.StartDate.Date < trip.StartDate.Date || requestActivity.EndDate.Date > trip.EndDate.Date)
            {
                ModelState.AddModelError(nameof(Activity.StartDate),
                    $"Activitatea trebuie să fie în perioada călătoriei (" +
                    $"{trip.StartDate.Date.ToString("dd.MM.yyyy")} - {trip.EndDate.Date.ToString("dd.MM.yyyy")})");
            }

            if (ModelState.IsValid)
            {
                activity.Title = requestActivity.Title;
                activity.Description = requestActivity.Description;
                activity.StartDate = requestActivity.StartDate;
                activity.EndDate = requestActivity.EndDate;
                activity.UpdatedAt = DateTime.Now;
                if (imageFile != null)
                {
                    var imageList = await _db.ActivityMedia.Where(m => m.ActivityId == id && m.Type == ActivityMediaType.Image).ToListAsync();
                    foreach (var m in imageList)
                    {
                        _media.Delete(m.FilePath);
                        _db.ActivityMedia.Remove(m);
                    }
                    string path = await _media.SaveAsync(imageFile, activity.TripId);
                    _db.ActivityMedia.Add(new ActivityMedia { ActivityId = id, Type = ActivityMediaType.Image, FilePath = path });
                }

                if (videoFile != null)
                {
                    var videoList = await _db.ActivityMedia.Where(m => m.ActivityId == id && m.Type == ActivityMediaType.UploadedVideo).ToListAsync();
                    foreach (var m in videoList)
                    {
                        _media.Delete(m.FilePath);
                        _db.ActivityMedia.Remove(m);
                    }
                    string path = await _media.SaveAsync(videoFile, activity.TripId);
                    _db.ActivityMedia.Add(new ActivityMedia { ActivityId = id, Type = ActivityMediaType.UploadedVideo, FilePath = path });
                }

                var oldEmbeds = await _db.ActivityMedia.Where(m => m.ActivityId == id && m.Type == ActivityMediaType.Embed).ToListAsync();
                _db.ActivityMedia.RemoveRange(oldEmbeds);
                if (embedUrl != null)
                {
                    _db.ActivityMedia.Add(new ActivityMedia { ActivityId = id, Type = ActivityMediaType.Embed, EmbedUrl = embedUrl });
                }
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Editarea a fost realizată cu succes.";
                return RedirectToAction("Show", "Trips", new { id = activity.TripId });
            }

            requestActivity.Id = id;
            requestActivity.TripId = activity.TripId;
            requestActivity.Media = await _db.ActivityMedia.Where(m => m.ActivityId == id).ToListAsync();
            return View(requestActivity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id) 
        {
            Activity? activity = await _db.Activities.FindAsync(id);

            if (activity == null)
            {
                return NotFound();
            }

            if (!await _access.IsOrganizerAsync(activity.TripId, _userManager.GetUserId(User)))
            {
                TempData["ErrorMessage"] = "Doar organizatorul poate șterge activități.";
                return RedirectToAction("Show", "Trips", new { id = activity.TripId });
            }

            int tripId = activity.TripId;
            var mediaList = await _db.ActivityMedia.Where(m => m.ActivityId == id).ToListAsync();
            foreach(var m in mediaList)
            {
                _media.Delete(m.FilePath);
            }
            _db.Activities.Remove(activity);
            await _db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Ștergerea a fost realizată cu succes";
            return RedirectToAction("Show", "Trips", new { id = tripId });

        }

        [HttpGet]
        public async Task<IActionResult> Show(int id)
        {
            Activity? activity = await _db.Activities
                .Include(a => a.Trip)
                .Include(a => a.Media)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (activity == null)
            {
                return NotFound();
            }

            string? userId = _userManager.GetUserId(User);

            if (!(await _access.IsTripMemberAsync(activity.TripId, userId)) && !(User.IsInRole("Admin")))
            {
                TempData["ErrorMessage"] = "Nu ai acces la această activitate.";
                return RedirectToAction("Index", "Trips");
            }

            ViewBag.isOrganizer = await _access.IsOrganizerAsync(activity.TripId, userId);
            return View(activity);
        }

    }
}
