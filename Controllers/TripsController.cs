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
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            ViewBag.Trips = trips;
            return View();
        }

        public async Task<IActionResult> Show(int id)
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

            return View(trip);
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