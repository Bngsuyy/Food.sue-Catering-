using System.Security.Claims;
using Catering.Web.Data;
using Catering.Web.Models;
using Catering.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catering.Web.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Settings()
        {
            int userId = GetCurrentUserId();
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound();

            var model = new AccountSettingsViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                Latitude = user.Latitude,
                Longitude = user.Longitude
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Settings(AccountSettingsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int userId = GetCurrentUserId();
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound();

            model.Email = model.Email.Trim().ToLower();

            // Check if email is already taken by another user
            if (_context.Users.Any(u => u.Email == model.Email && u.Id != userId))
            {
                ModelState.AddModelError("Email", "This email is already in use by another account.");
                return View(model);
            }

            user.FullName = model.FullName.Trim();
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber?.Trim();
            user.Address = model.Address?.Trim();
            user.Latitude = model.Latitude;
            user.Longitude = model.Longitude;

            _context.SaveChanges();

            TempData["SuccessMessage"] = "Your profile has been updated successfully.";
            return RedirectToAction("Settings");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int userId = GetCurrentUserId();
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound();

            if (!BCrypt.Net.BCrypt.Verify(model.CurrentPassword, user.PasswordHash))
            {
                ModelState.AddModelError("CurrentPassword", "The current password is incorrect.");
                return View(model);
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Your password has been changed successfully.";
            return RedirectToAction("Settings");
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim!);
        }
    }
}
