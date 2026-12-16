using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.Models;

namespace TripPlanner.Controllers
{
    [Authorize]
    public class TripsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public TripsController(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _db = db;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var trips = await _db.Trips
                .Include(t => t.Organizer)
                .Include(t => t.Participants)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            ViewBag.Trips = trips;
            return View();
        }

        public async Task<IActionResult> Show(int id, string? search)
        {
            Trip? trip = await _db.Trips
                .Include(t => t.Organizer)
                .Include(t => t.Activities)
                .Include(t => t.Participants!)
                    .ThenInclude(p => p.User)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trip == null)
            {
                return NotFound();
            }
            string? currentUserId = _userManager.GetUserId(User);
            bool isMember = trip.OrganizerId == currentUserId || (trip.Participants != null && trip.Participants.Any(p => p.UserId == currentUserId));

            if (!isMember && !User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "Doar organizatorul și participanții înscriși pot accesa detaliile acestei călătorii.";
                return RedirectToAction("Index");
            }

            if (!string.IsNullOrWhiteSpace(search) && _userManager.GetUserId(User) == trip.OrganizerId)
            {
                string searchTerm = search.Trim().ToLower();

                var existingParticipantIds = trip.Participants?
                    .Select(p => p.UserId)
                    .ToList() ?? new List<string>();

                var searchResults = await _db.Users
                    .Where(u => u.Id != trip.OrganizerId &&
                                !existingParticipantIds.Contains(u.Id) &&
                                (u.FirstName.ToLower().Contains(searchTerm) ||
                                 u.LastName.ToLower().Contains(searchTerm) ||
                                 (u.FirstName + " " + u.LastName).ToLower().Contains(searchTerm) ||
                                 (u.Email != null && u.Email.ToLower().Contains(searchTerm))))
                    .ToListAsync();

                ViewBag.SearchResults = searchResults;
                ViewBag.Search = search.Trim();
            }

            return View(trip);
        }

        [HttpGet]
        public async Task<IActionResult> MyTrips()
        {
            string? currentUserId = _userManager.GetUserId(User);
            var myTrips = await _db.Trips
                .Include(t => t.Organizer)
                .Include(t => t.Participants)
                .Where(t => t.OrganizerId == currentUserId || t.Participants!.Any(p => p.UserId == currentUserId))
                .ToListAsync();
            ViewBag.MyTrips = myTrips;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddParticipant(int tripId, string userId)
        {
            Trip? trip = await _db.Trips
                .Include(t => t.Participants)
                .FirstOrDefaultAsync(t => t.Id == tripId);

            if (trip == null)
            {
                return NotFound();
            }

            if (trip.OrganizerId != _userManager.GetUserId(User))
            {
                TempData["ErrorMessage"] = "Doar organizatorul călătoriei poate adăuga participanți.";
                return RedirectToAction("Show", new { id = tripId });
            }

            if (string.IsNullOrWhiteSpace(userId) || userId == trip.OrganizerId)
            {
                TempData["ErrorMessage"] = "Utilizator invalid sau este deja organizatorul călătoriei.";
                return RedirectToAction("Show", new { id = tripId });
            }

            var userToAdd = await _userManager.FindByIdAsync(userId);
            if (userToAdd == null)
            {
                TempData["ErrorMessage"] = "Utilizatorul selectat nu există.";
                return RedirectToAction("Show", new { id = tripId });
            }

            bool alreadyParticipant = await _db.TripParticipants
                .AnyAsync(tp => tp.TripId == tripId && tp.UserId == userId);

            if (alreadyParticipant)
            {
                TempData["ErrorMessage"] = "Acest utilizator este deja înscris în călătorie.";
                return RedirectToAction("Show", new { id = tripId });
            }

            var newParticipant = new TripParticipant
            {
                TripId = tripId,
                UserId = userId,
                JoinedAt = DateTime.Now
            };

            _db.TripParticipants.Add(newParticipant);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Participantul a fost adăugat cu succes!";
            return RedirectToAction("Show", new { id = tripId });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveParticipant(int tripId, string userId)
        {
            Trip? trip = await _db.Trips.FindAsync(tripId);
            if (trip == null)
            {
                return NotFound();
            }

            if (trip.OrganizerId != _userManager.GetUserId(User))
            {
                TempData["ErrorMessage"] = "Doar organizatorul călătoriei poate elimina participanți.";
                return RedirectToAction("Show", new { id = tripId });
            }

            if (userId == trip.OrganizerId)
            {
                TempData["ErrorMessage"] = "Organizatorul nu poate fi eliminat din călătorie.";
                return RedirectToAction("Show", new { id = tripId });
            }

            var participant = await _db.TripParticipants
                .FirstOrDefaultAsync(tp => tp.TripId == tripId && tp.UserId == userId);

            if (participant == null)
            {
                TempData["ErrorMessage"] = "Participantul nu a fost găsit în această călătorie.";
                return RedirectToAction("Show", new { id = tripId });
            }

            _db.TripParticipants.Remove(participant);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Participantul a fost eliminat din călătorie.";
            return RedirectToAction("Show", new { id = tripId });
        }

        public IActionResult New()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> New(Trip tp)
        {
            tp.OrganizerId = _userManager.GetUserId(User);
            tp.CreatedAt = DateTime.Now;

            if (tp.EndDate.Date < tp.StartDate.Date)
            {
                ModelState.AddModelError(nameof(Trip.EndDate), "Data de sfârșit nu poate fi anterioară datei de început.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Trips.Add(tp);
                    await _db.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Călătoria a fost creată cu succes!";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    TempData["ErrorMessage"] = "A apărut o eroare la salvarea călătoriei.";
                    return View(tp);
                }
            }

            return View(tp);
        }

        public async Task<IActionResult> Edit(int id)
        {
            Trip? trip = await _db.Trips.FindAsync(id);
            if (trip == null)
            {
                return NotFound();
            }

            if (trip.OrganizerId == _userManager.GetUserId(User) || User.IsInRole("Admin"))
            {
                return View(trip);
            }

            TempData["ErrorMessage"] = "Nu aveți dreptul să editați o călătorie care nu vă aparține.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Trip requestTrip)
        {
            Trip? trip = await _db.Trips.FindAsync(id);
            if (trip == null)
            {
                return NotFound();
            }

            if (trip.OrganizerId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "Nu aveți dreptul să editați o călătorie care nu vă aparține.";
                return RedirectToAction("Index");
            }

            if (requestTrip.EndDate.Date < requestTrip.StartDate.Date)
            {
                ModelState.AddModelError(nameof(Trip.EndDate), "Data de sfârșit nu poate fi anterioară datei de început.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    trip.Title = requestTrip.Title;
                    trip.Destination = requestTrip.Destination;
                    trip.Description = requestTrip.Description;
                    trip.StartDate = requestTrip.StartDate;
                    trip.EndDate = requestTrip.EndDate;

                    await _db.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Călătoria a fost modificată cu succes!";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    TempData["ErrorMessage"] = "A apărut o eroare la actualizarea călătoriei.";
                    requestTrip.Id = id;
                    return View(requestTrip);
                }
            }

            requestTrip.Id = id;
            return View(requestTrip);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            Trip? trip = await _db.Trips.FindAsync(id);
            if (trip == null)
            {
                return NotFound();
            }

            if (trip.OrganizerId == _userManager.GetUserId(User) || User.IsInRole("Admin"))
            {
                try
                {
                    _db.Trips.Remove(trip);
                    await _db.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Călătoria a fost ștearsă cu succes!";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    TempData["ErrorMessage"] = "A apărut o eroare la ștergerea călătoriei.";
                    return RedirectToAction("Index");
                }
            }

            TempData["ErrorMessage"] = "Nu aveți dreptul să ștergeți o călătorie care nu vă aparține.";
            return RedirectToAction("Index");
        }
    }
}