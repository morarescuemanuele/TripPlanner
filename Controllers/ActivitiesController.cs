using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using TripPlanner.Data;
using TripPlanner.Models;

namespace TripPlanner.Controllers
{
    [Authorize]
    public class ActivitiesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public ActivitiesController(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private bool IsOrganizer(Trip trip)
        {
            if (trip.OrganizerId == _userManager.GetUserId(User))
            {
                return true;
            }

            return false;
        }

        [HttpGet]
        public async Task<IActionResult> New(int tripId)
        {
            Trip? trip = await _db.Trips.FindAsync(tripId);

            if (trip == null)
            {
                return NotFound();
            }

            if (!IsOrganizer(trip))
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
        public async Task<IActionResult> New(Activity activity)
        {
            Trip? trip = await _db.Trips.FindAsync(activity.TripId);

            if (trip == null)
            {
                return NotFound();
            }

            if (!IsOrganizer(trip))
            {
                TempData["ErrorMessage"] = "Doar organizatorul poate adăuga activități.";
                return RedirectToAction("Show", "Trips", new { id = activity.TripId });
            }

            if (ModelState.IsValid)
            {
                activity.CreatedAt = DateTime.Now;
                activity.UpdatedAt = DateTime.Now;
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
                .Include(a => a.Trip)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (activity == null)
            {
                return NotFound();
            }

            if (!IsOrganizer(activity.Trip!))
            {
                TempData["ErrorMessage"] = "Doar organizatorul poate edita activități.";
                return RedirectToAction("Show", "Trips", new { id = activity.TripId });
            }

            return View(activity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Activity requestActivity)
        {
            Activity? activity = await _db.Activities
                .Include(a => a.Trip)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (activity == null)
            {
                return NotFound();
            }

            if (!IsOrganizer(activity.Trip!))
            {
                TempData["ErrorMessage"] = "Doar organizatorul poate edita activități.";
                return RedirectToAction("Show", "Trips", new { id = activity.TripId });
            }

            if (ModelState.IsValid)
            {
                activity.Title = requestActivity.Title;
                activity.Description = requestActivity.Description;
                activity.StartDate = requestActivity.StartDate;
                activity.EndDate = requestActivity.EndDate;
                activity.UpdatedAt = DateTime.Now;
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Editarea a fost realizată cu succes.";
                return RedirectToAction("Show", "Trips", new { id = activity.TripId });
            }

            requestActivity.Id = id;
            requestActivity.TripId = activity.TripId;
            return View(requestActivity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id) 
        {
            Activity? activity = await _db.Activities
                .Include(a => a.Trip)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (activity == null)
            {
                return NotFound();
            }

            if (!IsOrganizer(activity.Trip!))
            {
                TempData["ErrorMessage"] = "Doar organizatorul poate șterge activități.";
                return RedirectToAction("Show", "Trips", new { id = activity.TripId });
            }

            int tripId = activity.TripId;       //tp-20 sterge fisierele media
            _db.Activities.Remove(activity);
            await _db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Ștergerea a fost realizată cu succes";
            return RedirectToAction("Show", "Trips", new { id = tripId });

        }

    }
}
