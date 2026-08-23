using System.Security.Claims;
using Catering.Web.Data;
using Catering.Web.Services;
using Catering.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catering.Web.Controllers
{
    [Authorize]
    public class LocationController : Controller
    {
        private readonly AppDbContext _context;
        private readonly LocationDistanceService _locationDistanceService;

        public LocationController(
            AppDbContext context,
            LocationDistanceService locationDistanceService)
        {
            _context = context;
            _locationDistanceService = locationDistanceService;
        }

        [HttpGet]
        public IActionResult MyLocation()
        {
            int userId = GetCurrentUserId();

            if (User.IsInRole("User"))
            {
                var user = _context.Users.FirstOrDefault(u => u.Id == userId);

                if (user == null)
                {
                    return NotFound();
                }

                var model = new LocationViewModel
                {
                    Address = user.Address,
                    Latitude = user.Latitude ?? 0,
                    Longitude = user.Longitude ?? 0,
                    Role = "User"
                };

                return View(model);
            }

            if (User.IsInRole("Caterer"))
            {
                var catererProfile = _context.CatererProfiles
                    .FirstOrDefault(c => c.UserId == userId);

                if (catererProfile == null)
                {
                    return NotFound("Caterer profile not found.");
                }

                var model = new LocationViewModel
                {
                    Address = catererProfile.Address,
                    Latitude = catererProfile.Latitude ?? 0,
                    Longitude = catererProfile.Longitude ?? 0,
                    Role = "Caterer"
                };

                return View(model);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MyLocation(LocationViewModel model)
        {
            int userId = GetCurrentUserId();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Latitude == 0 && model.Longitude == 0)
            {
                ModelState.AddModelError("", "Please enter a valid latitude and longitude.");
                return View(model);
            }

            if (User.IsInRole("User"))
            {
                var user = _context.Users.FirstOrDefault(u => u.Id == userId);

                if (user == null)
                {
                    return NotFound();
                }

                user.Address = model.Address;
                user.Latitude = model.Latitude;
                user.Longitude = model.Longitude;

                _context.SaveChanges();

                TempData["Success"] = "Your location has been updated.";

                return RedirectToAction("MyLocation");
            }

            if (User.IsInRole("Caterer"))
            {
                var catererProfile = _context.CatererProfiles
                    .FirstOrDefault(c => c.UserId == userId);

                if (catererProfile == null)
                {
                    return NotFound("Caterer profile not found.");
                }

                catererProfile.Address = model.Address;
                catererProfile.Latitude = model.Latitude;
                catererProfile.Longitude = model.Longitude;

                _context.SaveChanges();

                TempData["Success"] = "Your business location has been updated.";

                return RedirectToAction("MyLocation");
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Authorize(Roles = "User")]
        public IActionResult CatererDistances()
        {
            int userId = GetCurrentUserId();

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);

            if (user == null)
            {
                return NotFound();
            }

            if (!user.Latitude.HasValue || !user.Longitude.HasValue)
            {
                TempData["Error"] = "Please set your location first.";
                return RedirectToAction("MyLocation");
            }

            var caterers = _context.CatererProfiles
                .Include(c => c.User)
                .Where(c =>
                    c.IsApproved &&
                    c.Latitude.HasValue &&
                    c.Longitude.HasValue)
                .ToList();

            var result = new List<CatererDistanceViewModel>();

            foreach (var caterer in caterers)
            {
                double distanceKm = _locationDistanceService.GetDistanceKmByCoordinates(
                    user.Latitude.Value,
                    user.Longitude.Value,
                    caterer.Latitude!.Value,
                    caterer.Longitude!.Value
                );

                result.Add(new CatererDistanceViewModel
                {
                    CatererProfileId = caterer.Id,
                    BusinessName = caterer.BusinessName,
                    Address = caterer.Address,
                    Latitude = caterer.Latitude.Value,
                    Longitude = caterer.Longitude.Value,
                    DistanceKm = distanceKm,
                    IsNearby = distanceKm <= _locationDistanceService.MaxDistanceKm
                });
            }

            result = result
                .OrderBy(c => c.DistanceKm)
                .ToList();

            ViewBag.MaxDistanceKm = _locationDistanceService.MaxDistanceKm;

            return View(result);
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userIdClaim))
            {
                throw new UnauthorizedAccessException("User ID claim not found.");
            }

            return int.Parse(userIdClaim);
        }
    }
}
