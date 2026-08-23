using Catering.Web.Data;
using Catering.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catering.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalUsers = _context.Users.Count(u => u.Role == "User");
            ViewBag.TotalCaterers = _context.Users.Count(u => u.Role == "Caterer");
            ViewBag.TotalAdmins = _context.Users.Count(u => u.Role == "Admin");

            ViewBag.TotalMenuItems = _context.MenuItems.Count();
            ViewBag.TotalOrders = _context.Orders.Count();

            ViewBag.TotalRevenue = _context.Orders
                .Where(o => o.PaymentStatus == "Paid")
                .Sum(o => (decimal?)o.TotalPrice) ?? 0;

            ViewBag.TotalRatings = _context.Ratings.Count();

            ViewBag.RecentLogs = _context.SystemLogs
                .OrderByDescending(l => l.CreatedAt)
                .Take(5)
                .ToList();

            return View();
        }

        [HttpGet]
        public IActionResult Logs(string? search, string? level, int page = 1)
        {
            int pageSize = 10;

            var query = _context.SystemLogs
                .Include(l => l.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(l =>
                    l.Action.Contains(search) ||
                    l.Description.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(level))
            {
                query = query.Where(l => l.Level == level);
            }

            int totalLogs = query.Count();

            var logs = query
                .OrderByDescending(l => l.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Search = search;
            ViewBag.Level = level;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalLogs / (double)pageSize);

            return View(logs);
        }

        [HttpGet]
        public IActionResult Users(string? search, string? role, int page = 1)
        {
            int pageSize = 10;
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u => u.Email.Contains(search) || u.FullName.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(role))
            {
                query = query.Where(u => u.Role == role);
            }

            int totalUsers = query.Count();
            var users = query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new AdminUserViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role
                })
                .ToList();

            ViewBag.Search = search;
            ViewBag.Role = role;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalUsers / (double)pageSize);

            return View(users);
        }

        [HttpGet]
        public IActionResult Orders(string? status, string? search, int page = 1)
        {
            int pageSize = 10;
            var query = _context.Orders
                .Include(o => o.User)
                .Include(o => o.CatererProfile)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(o => o.OrderNumber.Contains(search));
            }

            int totalOrders = query.Count();
            var orders = query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Status = status;
            ViewBag.Search = search;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalOrders / (double)pageSize);

            return View(orders);
        }
    }
}