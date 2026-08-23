using System.Security.Claims;
using Catering.Web.Data;
using Catering.Web.Services;
using Catering.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catering.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly LocationDistanceService _locationDistanceService;

        public HomeController(
            AppDbContext context,
            LocationDistanceService locationDistanceService)
        {
            _context = context;
            _locationDistanceService = locationDistanceService;
        }

        public async Task<IActionResult> Index(HomeFilterViewModel filter)
        {
            int? currentUserId = GetCurrentUserIdOrNull();

            var currentUser = currentUserId.HasValue
                ? _context.Users.FirstOrDefault(u => u.Id == currentUserId.Value)
                : null;

            bool canApplyLocationFilter =
                currentUser != null &&
                currentUser.Latitude.HasValue &&
                currentUser.Longitude.HasValue;

            // Fetch dropdown data
            var caterers = await _context.CatererProfiles.Where(c => c.IsApproved).ToListAsync();
            filter.AvailableCaterers = caterers.Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.BusinessName,
                Selected = filter.CatererId == c.Id
            }).ToList();

            var hardcodedDistricts = new List<string> { "Çankaya", "Keçiören", "Etimesgut", "Sincan", "Yenimahalle", "Mamak", "Gölbaşı", "Pursaklar", "Altındağ", "Çubuk", "Eryaman", "Batıkent" };
            filter.AvailableDistricts = hardcodedDistricts.OrderBy(d => d).ToList();

            var query = _context.MenuItems
                .Include(m => m.CatererProfile)
                .Where(m => m.IsAvailable)
                .AsQueryable();

            // Search query
            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                var search = filter.SearchQuery.ToLower();
                query = query.Where(m => m.Name.ToLower().Contains(search) || m.Description.ToLower().Contains(search) || m.CatererProfile.BusinessName.ToLower().Contains(search));
            }

            // Caterer filter
            if (filter.CatererId.HasValue)
            {
                query = query.Where(m => m.CatererProfileId == filter.CatererId.Value);
            }

            // District filter
            if (!string.IsNullOrWhiteSpace(filter.District))
            {
                query = query.Where(m =>
                    m.CatererProfile.Address != null &&
                    m.CatererProfile.Address.Contains(filter.District));
            }

            // Category filter
            if (!string.IsNullOrWhiteSpace(filter.Category) && Enum.TryParse<Catering.Web.Models.MenuCategory>(filter.Category, out var parsedCategory))
            {
                query = query.Where(m => m.Category == parsedCategory);
            }

            // Protein filter
            if (!string.IsNullOrWhiteSpace(filter.Protein))
            {
                if (filter.Protein == "0-20g") query = query.Where(m => m.Protein >= 0 && m.Protein <= 20);
                else if (filter.Protein == "20-40g") query = query.Where(m => m.Protein > 20 && m.Protein <= 40);
                else if (filter.Protein == "40g+") query = query.Where(m => m.Protein > 40);
            }

            // Calories filter
            if (!string.IsNullOrWhiteSpace(filter.Calories))
            {
                if (filter.Calories == "<300") query = query.Where(m => m.Calories < 300);
                else if (filter.Calories == "300-600") query = query.Where(m => m.Calories >= 300 && m.Calories <= 600);
                else if (filter.Calories == "600-900") query = query.Where(m => m.Calories > 600 && m.Calories <= 900);
                else if (filter.Calories == "900+") query = query.Where(m => m.Calories > 900);
            }

            var menuItemsRaw = await query.OrderByDescending(m => m.CreatedAt).ToListAsync();

            var menuItems = new List<MenuItemCardViewModel>();

            foreach (var m in menuItemsRaw)
            {
                double? distanceKm = null;

                if (canApplyLocationFilter)
                {
                    if (!m.CatererProfile.Latitude.HasValue || !m.CatererProfile.Longitude.HasValue)
                    {
                        continue;
                    }

                    distanceKm = _locationDistanceService.GetDistanceKmByCoordinates(
                        currentUser!.Latitude!.Value,
                        currentUser.Longitude!.Value,
                        m.CatererProfile.Latitude.Value,
                        m.CatererProfile.Longitude.Value
                    );

                    if (distanceKm > _locationDistanceService.MaxDistanceKm)
                    {
                        continue;
                    }
                }

                var avgMenuRating = _context.Ratings.Any(r => r.MenuItemId == m.Id)
                        ? _context.Ratings.Where(r => r.MenuItemId == m.Id).Average(r => r.MenuRating)
                        : 0;

                // Rating filter (done after calculating rating)
                if (!string.IsNullOrWhiteSpace(filter.Rating))
                {
                    double minRating = 0;
                    if (filter.Rating == "1+") minRating = 1;
                    else if (filter.Rating == "2+") minRating = 2;
                    else if (filter.Rating == "3+") minRating = 3;
                    else if (filter.Rating == "4+") minRating = 4;
                    else if (filter.Rating == "5") minRating = 5;

                    if (avgMenuRating < minRating) continue;
                }

                var card = new MenuItemCardViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Price = m.Price,
                    Description = m.Description,
                    ImagePath = m.ImagePath,
                    Category = m.Category.ToString(),
                    CatererName = m.CatererProfile.BusinessName,
                    DistanceKm = distanceKm,

                    IsFavorite = currentUserId.HasValue &&
                        _context.FavoriteMenus.Any(f =>
                            f.UserId == currentUserId.Value &&
                            f.MenuItemId == m.Id),

                    AverageMenuRating = avgMenuRating,

                    AverageCatererRating = _context.Ratings.Any(r => r.CatererProfileId == m.CatererProfileId)
                        ? _context.Ratings.Where(r => r.CatererProfileId == m.CatererProfileId).Average(r => r.CatererRating)
                        : 0,

                    RatingCount = _context.Ratings.Count(r => r.MenuItemId == m.Id)
                };

                menuItems.Add(card);
            }

            filter.MenuItems = menuItems;

            ViewBag.LocationFilteringApplied = canApplyLocationFilter;
            ViewBag.MaxDistanceKm = _locationDistanceService.MaxDistanceKm;

            ViewBag.LocationMessage = canApplyLocationFilter
                ? $"Showing caterers within {_locationDistanceService.MaxDistanceKm} km of your location."
                : "Location data is missing. Showing all available menu items.";

            return View(filter);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            int? currentUserId = GetCurrentUserIdOrNull();

            var menuItem = _context.MenuItems
                .Include(m => m.CatererProfile)
                .Include(m => m.CustomizationGroups)
                    .ThenInclude(g => g.Options)
                .Include(m => m.MenuItemTags)
                    .ThenInclude(mt => mt.MenuTag)
                .FirstOrDefault(m => m.Id == id && m.IsAvailable);

            if (menuItem == null)
            {
                return NotFound();
            }

            menuItem.CustomizationGroups = menuItem.CustomizationGroups
                .OrderBy(g => g.DisplayOrder)
                .ThenBy(g => g.Id)
                .ToList();

            foreach (var group in menuItem.CustomizationGroups)
            {
                group.Options = group.Options
                    .Where(o => o.IsAvailable)
                    .OrderBy(o => o.DisplayOrder)
                    .ThenBy(o => o.Id)
                    .ToList();
            }

            ViewBag.AverageMenuRating = _context.Ratings.Any(r => r.MenuItemId == id)
                ? _context.Ratings.Where(r => r.MenuItemId == id).Average(r => r.MenuRating)
                : 0;

            ViewBag.MenuRatingCount = _context.Ratings.Count(r => r.MenuItemId == id);

            ViewBag.AverageCatererRating = _context.Ratings.Any(r => r.CatererProfileId == menuItem.CatererProfileId)
                ? _context.Ratings.Where(r => r.CatererProfileId == menuItem.CatererProfileId).Average(r => r.CatererRating)
                : 0;

            ViewBag.IsFavorite = currentUserId.HasValue &&
                _context.FavoriteMenus.Any(f =>
                    f.UserId == currentUserId.Value &&
                    f.MenuItemId == id);

            return View(menuItem);
        }

        [HttpGet]
        public IActionResult UserDashboard()
        {
            int? userId = GetCurrentUserIdOrNull();

            if (!userId.HasValue)
            {
                return RedirectToAction("Login", "Auth");
            }

            var userOrders = _context.Orders
                .Include(o => o.CatererProfile)
                .Where(x => x.UserId == userId.Value)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            ViewBag.TotalOrders = userOrders.Count;
            ViewBag.TotalSpent = userOrders.Sum(x => x.TotalPrice);

            ViewBag.FavoriteCount = _context.FavoriteMenus
                .Count(x => x.UserId == userId.Value);

            ViewBag.NotificationCount = _context.Notifications
                .Count(x => x.UserId == userId.Value && !x.IsRead);

            ViewBag.RecentOrders = userOrders.Take(5).ToList();

            return View();
        }

        private int? GetCurrentUserIdOrNull()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(userIdClaim, out int userId))
            {
                return userId;
            }

            return null;
        }
    }
}
