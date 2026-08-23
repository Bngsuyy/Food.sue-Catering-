using System.Security.Claims;
using Catering.Web.Data;
using Catering.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catering.Web.Controllers
{
    [Authorize(Roles = "User")]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly DocumentService _documentService;

        public OrdersController(
            AppDbContext context,
            DocumentService documentService)
        {
            _context = context;
            _documentService = documentService;
        }

        [HttpGet]
        public IActionResult MyOrders()
        {
            int userId = GetCurrentUserId();

            var orders = _context.Orders
                .Include(o => o.CatererProfile)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            int userId = GetCurrentUserId();

            var order = _context.Orders
                .Include(o => o.CatererProfile)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Customizations)
                .FirstOrDefault(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound("Order not found.");
            }

            var ratedOrderItemIds = _context.Ratings
                .Where(r => r.OrderId == order.Id && r.UserId == userId)
                .Select(r => r.OrderItemId)
                .ToList();

            ViewBag.RatedOrderItemIds = ratedOrderItemIds;

            return View(order);
        }

        [HttpGet]
        public IActionResult DownloadReceipt(int id)
        {
            int userId = GetCurrentUserId();

            var order = _context.Orders
                .Include(o => o.User)
                .Include(o => o.CatererProfile)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Customizations)
                .FirstOrDefault(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound("Order not found.");
            }

            string pdfPath = _documentService.GenerateReceiptPdf(order);

            byte[] bytes = System.IO.File.ReadAllBytes(pdfPath);

            return File(
                bytes,
                "application/pdf",
                $"receipt_{order.OrderNumber}.pdf"
            );
        }

        [HttpGet]
        public IActionResult DownloadAgreement(int id)
        {
            int userId = GetCurrentUserId();

            var order = _context.Orders
                .Include(o => o.User)
                .Include(o => o.CatererProfile)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Customizations)
                .FirstOrDefault(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound("Order not found.");
            }

            string pdfPath = _documentService.GenerateAgreementPdf(order);

            byte[] bytes = System.IO.File.ReadAllBytes(pdfPath);

            return File(
                bytes,
                "application/pdf",
                $"agreement_{order.OrderNumber}.pdf"
            );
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