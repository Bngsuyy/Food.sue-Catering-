using System.Security.Claims;
using Catering.Web.Data;
using Catering.Web.Models;
using Catering.Web.Services;
using Catering.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catering.Web.Controllers
{
    [Authorize(Roles = "User")]
    public class RatingsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly LogService _logService;

        public RatingsController(AppDbContext context, LogService logService)
        {
            _context = context;
            _logService = logService;
        }

        [HttpGet]
        public IActionResult Create(int orderItemId)
        {
            int userId = GetCurrentUserId();

            var orderItem = _context.OrderItems
                .Include(oi => oi.Order)
                    .ThenInclude(o => o.CatererProfile)
                .Include(oi => oi.MenuItem)
                .FirstOrDefault(oi =>
                    oi.Id == orderItemId &&
                    oi.Order.UserId == userId);

            if (orderItem == null)
            {
                return NotFound("Order item not found.");
            }

            if (orderItem.Order.Status != "Completed")
            {
                return BadRequest("You can only rate completed orders.");
            }

            bool alreadyRated = _context.Ratings
                .Any(r => r.OrderItemId == orderItem.Id && r.UserId == userId);

            if (alreadyRated)
            {
                return RedirectToAction("Details", "Orders", new { id = orderItem.OrderId });
            }

            var model = new RatingViewModel
            {
                OrderId = orderItem.OrderId,
                OrderItemId = orderItem.Id,
                MenuItemId = orderItem.MenuItemId,
                CatererProfileId = orderItem.Order.CatererProfileId,
                MenuItemName = orderItem.MenuItemNameSnapshot,
                CatererName = orderItem.Order.CatererProfile.BusinessName
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RatingViewModel model)
        {
            int userId = GetCurrentUserId();

            var orderItem = _context.OrderItems
                .Include(oi => oi.Order)
                .FirstOrDefault(oi =>
                    oi.Id == model.OrderItemId &&
                    oi.OrderId == model.OrderId &&
                    oi.Order.UserId == userId);

            if (orderItem == null)
            {
                return NotFound("Order item not found.");
            }

            if (orderItem.Order.Status != "Completed")
            {
                ModelState.AddModelError("", "You can only rate completed orders.");
                return View(model);
            }

            bool alreadyRated = _context.Ratings
                .Any(r => r.OrderItemId == model.OrderItemId && r.UserId == userId);

            if (alreadyRated)
            {
                ModelState.AddModelError("", "You have already rated this item.");
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var rating = new Rating
            {
                OrderId = model.OrderId,
                OrderItemId = model.OrderItemId,
                UserId = userId,
                MenuItemId = model.MenuItemId,
                CatererProfileId = model.CatererProfileId,
                MenuRating = model.MenuRating,
                CatererRating = model.CatererRating,
                Comment = model.Comment,
                CreatedAt = DateTime.Now
            };

            _context.Ratings.Add(rating);
            _context.SaveChanges();

            _logService.AddLog(
                userId,
                "Rating Submitted",
                $"User rated menu item #{model.MenuItemId} and caterer #{model.CatererProfileId}."
            );

            return RedirectToAction("Details", "Orders", new { id = model.OrderId });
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