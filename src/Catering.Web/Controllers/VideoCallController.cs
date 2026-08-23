using Catering.Web.Data;
using Catering.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Catering.Web.Controllers
{
    [Authorize]
    public class VideoCallController : Controller
    {
        private readonly AppDbContext _context;

        public VideoCallController(AppDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }

        private string GetCurrentUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? "User";
        }

        [HttpGet]
        public IActionResult Room(int orderId)
        {
            var order = _context.Orders
                .Include(o => o.User)
                .Include(o => o.CatererProfile)
                    .ThenInclude(cp => cp.User)
                .FirstOrDefault(o => o.Id == orderId);

            if (order == null)
            {
                return NotFound();
            }

            int userId = GetCurrentUserId();
            string role = GetCurrentUserRole();

            if (role == "User" && order.UserId != userId) return Unauthorized();
            if (role == "Caterer" && order.CatererProfile.UserId != userId) return Unauthorized();

            ViewBag.OrderId = order.Id;
            ViewBag.RoomId = $"order-{order.Id}";
            ViewBag.OrderNumber = order.OrderNumber;
            ViewBag.CurrentUserRole = role;

            if (role == "Caterer")
            {
                ViewBag.OtherSideName = order.User?.FullName ?? "Customer";
            }
            else
            {
                ViewBag.OtherSideName = order.CatererProfile?.BusinessName ?? "Caterer";
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult StartCall(int orderId)
        {
            var order = _context.Orders
                .Include(o => o.User)
                .Include(o => o.CatererProfile)
                    .ThenInclude(cp => cp.User)
                .FirstOrDefault(o => o.Id == orderId);

            if (order == null)
            {
                return NotFound();
            }

            int userId = GetCurrentUserId();
            string role = GetCurrentUserRole();

            if (role == "User" && order.UserId != userId) return Unauthorized();
            if (role == "Caterer" && order.CatererProfile.UserId != userId) return Unauthorized();

            int notifyUserId = role == "User" ? order.CatererProfile.UserId : order.UserId;
            string notifyTitle = role == "User" 
                ? $"Incoming live call from customer for Order #{order.OrderNumber}" 
                : $"Incoming live call from caterer for Order #{order.OrderNumber}";
            string notifyMessage = role == "User"
                ? $"Customer ({order.User?.FullName}) is calling you regarding order {order.OrderNumber}."
                : $"Caterer ({order.CatererProfile?.BusinessName}) is calling you regarding order {order.OrderNumber}.";
            
            _context.Notifications.Add(new Notification
            {
                UserId = notifyUserId,
                Title = notifyTitle,
                Message = notifyMessage,
                Type = "VideoCall",
                Link = $"/VideoCall/Room?orderId={order.Id}",
                CreatedAt = DateTime.Now
            });

            _context.SaveChanges();

            return RedirectToAction("Room", new { orderId = order.Id });
        }
    }
}