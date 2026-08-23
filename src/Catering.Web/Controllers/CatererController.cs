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
    [Authorize(Roles = "Caterer")]
    public class CatererController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly LogService _logService;

        public CatererController(
            AppDbContext context,
            IWebHostEnvironment environment,
            LogService logService)
        {
            _context = context;
            _environment = environment;
            _logService = logService;
        }

        [HttpGet]
public IActionResult Index()
{
    int userId = GetCurrentUserId();
    var catererProfile = GetCurrentCatererProfile(userId);

    var totalMenus = _context.MenuItems
        .Count(m => m.CatererProfileId == catererProfile.Id);

    var availableMenus = _context.MenuItems
        .Count(m => m.CatererProfileId == catererProfile.Id && m.IsAvailable);

    var allOrders = _context.Orders
        .Where(o => o.CatererProfileId == catererProfile.Id)
        .ToList();

    var completedOrders = allOrders.Count(o => o.Status == "Completed");
    var totalReceivedOrders = allOrders.Count;
    var pendingOrders = allOrders.Count(o => o.Status == "Paid" || o.Status == "Preparing");

    var totalRevenue = allOrders
        .Where(o => o.PaymentStatus == "Paid")
        .Sum(o => (decimal?)o.TotalPrice) ?? 0;

    var avgCatererRating = _context.Ratings
        .Where(r => r.CatererProfileId == catererProfile.Id)
        .Any()
            ? _context.Ratings
                .Where(r => r.CatererProfileId == catererProfile.Id)
                .Average(r => r.CatererRating)
            : 0;

    var totalRatingCount = _context.Ratings
        .Count(r => r.CatererProfileId == catererProfile.Id);

    var recentOrders = _context.Orders
        .Include(o => o.User)
        .Include(o => o.OrderItems)
        .Where(o => o.CatererProfileId == catererProfile.Id)
        .OrderByDescending(o => o.CreatedAt)
        .Take(5)
        .ToList();

    var topMenuItems = _context.OrderItems
        .Include(oi => oi.MenuItem)
        .Where(oi => oi.MenuItem != null &&
                     oi.MenuItem.CatererProfileId == catererProfile.Id)
        .GroupBy(oi => oi.MenuItemNameSnapshot)
        .Select(g => new
        {
            Name = g.Key,
            Count = g.Sum(x => x.Quantity)
        })
        .OrderByDescending(x => x.Count)
        .Take(3)
        .ToList()
        .Select(x => $"{x.Name} ({x.Count} orders)")
        .ToList();

    ViewBag.BusinessName = catererProfile.BusinessName;
    ViewBag.TotalMenus = totalMenus;
    ViewBag.AvailableMenus = availableMenus;
    ViewBag.CompletedOrders = completedOrders;
    ViewBag.TotalReceivedOrders = totalReceivedOrders;
    ViewBag.PendingOrders = pendingOrders;
    ViewBag.TotalRevenue = totalRevenue;
    ViewBag.AverageCatererRating = Math.Round(avgCatererRating, 1);
    ViewBag.TotalRatingCount = totalRatingCount;
    ViewBag.RecentOrders = recentOrders;
    ViewBag.TopMenuItems = topMenuItems;

    return View();
}

        [HttpGet]
        public IActionResult CreateMenu()
        {
            return View(new CreateMenuViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateMenu(CreateMenuViewModel model)
        {
            int userId = GetCurrentUserId();
            var catererProfile = GetCurrentCatererProfile(userId);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string imagePath;
            try
            {
                imagePath = SaveMenuImage(model.ImageFile!);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("ImageFile", ex.Message);
                return View(model);
            }

            var menuItem = new MenuItem
            {
                CatererProfileId = catererProfile.Id,
                Name = model.Name.Trim(),
                Price = model.Price,
                Description = model.Description.Trim(),
                Category = model.Category,
                Calories = model.Calories,
                Protein = model.Protein,
                ImagePath = imagePath,
                IsAvailable = true,
                CreatedAt = DateTime.Now
            };

            _context.MenuItems.Add(menuItem);
            _context.SaveChanges();

            GenerateDefaultCustomizations(menuItem.Id);

            _logService.AddLog(userId, "Menu Created", $"Caterer created menu item: {menuItem.Name}");

            return RedirectToAction("ManageCustomizations", new { id = menuItem.Id });
        }

        [HttpGet]
        public IActionResult MyMenus()
        {
            int userId = GetCurrentUserId();
            var catererProfile = GetCurrentCatererProfile(userId);

            var menus = _context.MenuItems
                .Where(m => m.CatererProfileId == catererProfile.Id)
                .OrderByDescending(m => m.CreatedAt)
                .ToList();

            return View(menus);
        }

        [HttpGet]
        public IActionResult EditMenu(int id)
        {
            int userId = GetCurrentUserId();
            var catererProfile = GetCurrentCatererProfile(userId);

            var menuItem = _context.MenuItems
                .FirstOrDefault(m => m.Id == id && m.CatererProfileId == catererProfile.Id);

            if (menuItem == null)
            {
                return NotFound("Menu item not found or you do not have permission to edit it.");
            }

            var model = new EditMenuViewModel
            {
                Id = menuItem.Id,
                Name = menuItem.Name,
                Price = menuItem.Price,
                Description = menuItem.Description,
                Category = menuItem.Category,
                Calories = menuItem.Calories,
                Protein = menuItem.Protein,
                IsAvailable = menuItem.IsAvailable,
                ExistingImagePath = menuItem.ImagePath
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditMenu(EditMenuViewModel model)
        {
            int userId = GetCurrentUserId();
            var catererProfile = GetCurrentCatererProfile(userId);

            var menuItem = _context.MenuItems
                .FirstOrDefault(m => m.Id == model.Id && m.CatererProfileId == catererProfile.Id);

            if (menuItem == null)
            {
                return NotFound("Menu item not found or you do not have permission to edit it.");
            }

            if (!ModelState.IsValid)
            {
                model.ExistingImagePath = menuItem.ImagePath;
                return View(model);
            }

            menuItem.Name = model.Name.Trim();
            menuItem.Price = model.Price;
            menuItem.Description = model.Description.Trim();
            menuItem.Category = model.Category;
            menuItem.Calories = model.Calories;
            menuItem.Protein = model.Protein;
            menuItem.IsAvailable = model.IsAvailable;
            menuItem.UpdatedAt = DateTime.Now;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                try
                {
                    string newImagePath = SaveMenuImage(model.ImageFile);
                    DeleteMenuImage(menuItem.ImagePath);
                    menuItem.ImagePath = newImagePath;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("ImageFile", ex.Message);
                    model.ExistingImagePath = menuItem.ImagePath;
                    return View(model);
                }
            }

            _context.SaveChanges();

            _logService.AddLog(userId, "Menu Updated", $"Caterer updated menu item: {menuItem.Name}");

            return RedirectToAction("MyMenus");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeactivateMenu(int id)
        {
            int userId = GetCurrentUserId();
            var catererProfile = GetCurrentCatererProfile(userId);

            var menuItem = _context.MenuItems
                .FirstOrDefault(m => m.Id == id && m.CatererProfileId == catererProfile.Id);

            if (menuItem == null)
            {
                return NotFound("Menu item not found or you do not have permission to update it.");
            }

            menuItem.IsAvailable = false;
            menuItem.UpdatedAt = DateTime.Now;

            _context.SaveChanges();

            _logService.AddLog(userId, "Menu Deactivated", $"Caterer deactivated menu item: {menuItem.Name}");

            return RedirectToAction("MyMenus");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ActivateMenu(int id)
        {
            int userId = GetCurrentUserId();
            var catererProfile = GetCurrentCatererProfile(userId);

            var menuItem = _context.MenuItems
                .FirstOrDefault(m => m.Id == id && m.CatererProfileId == catererProfile.Id);

            if (menuItem == null)
            {
                return NotFound("Menu item not found or you do not have permission to update it.");
            }

            menuItem.IsAvailable = true;
            menuItem.UpdatedAt = DateTime.Now;

            _context.SaveChanges();

            _logService.AddLog(userId, "Menu Activated", $"Caterer activated menu item: {menuItem.Name}");

            return RedirectToAction("MyMenus");
        }

        [HttpGet]
        public IActionResult ManageCustomizations(int id)
        {
            int userId = GetCurrentUserId();
            var catererProfile = GetCurrentCatererProfile(userId);

            var menuItem = _context.MenuItems
                .Include(m => m.CustomizationGroups)
                    .ThenInclude(g => g.Options)
                .FirstOrDefault(m => m.Id == id && m.CatererProfileId == catererProfile.Id);

            if (menuItem == null)
            {
                return NotFound("Menu item not found or you do not have permission to manage it.");
            }

            menuItem.CustomizationGroups = menuItem.CustomizationGroups
                .OrderBy(g => g.DisplayOrder)
                .ThenBy(g => g.Id)
                .ToList();

            foreach (var group in menuItem.CustomizationGroups)
            {
                group.Options = group.Options
                    .OrderBy(o => o.DisplayOrder)
                    .ThenBy(o => o.Id)
                    .ToList();
            }

            return View(menuItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddCustomizationGroup(
            int menuItemId,
            string name,
            string selectionType,
            bool isRequired,
            int minSelection,
            int maxSelection,
            int displayOrder)
        {
            int userId = GetCurrentUserId();
            var catererProfile = GetCurrentCatererProfile(userId);

            var menuItem = _context.MenuItems
                .FirstOrDefault(m => m.Id == menuItemId && m.CatererProfileId == catererProfile.Id);

            if (menuItem == null)
            {
                return NotFound("Menu item not found or you do not have permission to manage it.");
            }

            name = name?.Trim() ?? "";
            selectionType = selectionType?.Trim() ?? "";

            var allowedTypes = new[] { "Single", "Multiple", "Boolean" };

            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Group name is required.";
                return RedirectToAction("ManageCustomizations", new { id = menuItemId });
            }

            if (!allowedTypes.Contains(selectionType))
            {
                TempData["Error"] = "Invalid selection type.";
                return RedirectToAction("ManageCustomizations", new { id = menuItemId });
            }

            if (minSelection < 0 || maxSelection < 0 || minSelection > maxSelection)
            {
                TempData["Error"] = "Selection limits are invalid.";
                return RedirectToAction("ManageCustomizations", new { id = menuItemId });
            }

            var group = new CustomizationGroup
            {
                MenuItemId = menuItem.Id,
                Name = name,
                SelectionType = selectionType,
                IsRequired = isRequired,
                MinSelection = minSelection,
                MaxSelection = maxSelection,
                DisplayOrder = displayOrder
            };

            _context.CustomizationGroups.Add(group);
            _context.SaveChanges();

            _logService.AddLog(userId, "Customization Group Created", $"Group '{group.Name}' added to menu item '{menuItem.Name}'.");

            return RedirectToAction("ManageCustomizations", new { id = menuItemId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddCustomizationOption(
            int customizationGroupId,
            string name,
            decimal priceModifier,
            bool isDefault,
            bool isAvailable,
            int displayOrder)
        {
            int userId = GetCurrentUserId();
            var catererProfile = GetCurrentCatererProfile(userId);

            var group = _context.CustomizationGroups
                .Include(g => g.MenuItem)
                .FirstOrDefault(g =>
                    g.Id == customizationGroupId &&
                    g.MenuItem.CatererProfileId == catererProfile.Id);

            if (group == null)
            {
                return NotFound("Customization group not found or you do not have permission to manage it.");
            }

            name = name?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Option name is required.";
                return RedirectToAction("ManageCustomizations", new { id = group.MenuItemId });
            }

            var option = new CustomizationOption
            {
                CustomizationGroupId = group.Id,
                Name = name,
                PriceModifier = priceModifier,
                IsDefault = isDefault,
                IsAvailable = isAvailable,
                DisplayOrder = displayOrder
            };

            _context.CustomizationOptions.Add(option);
            _context.SaveChanges();

            _logService.AddLog(userId, "Customization Option Created", $"Option '{option.Name}' added to group '{group.Name}'.");

            return RedirectToAction("ManageCustomizations", new { id = group.MenuItemId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCustomizationOption(int id)
        {
            int userId = GetCurrentUserId();
            var catererProfile = GetCurrentCatererProfile(userId);

            var option = _context.CustomizationOptions
                .Include(o => o.CustomizationGroup)
                    .ThenInclude(g => g.MenuItem)
                .FirstOrDefault(o =>
                    o.Id == id &&
                    o.CustomizationGroup.MenuItem.CatererProfileId == catererProfile.Id);

            if (option == null)
            {
                return NotFound("Customization option not found or you do not have permission to delete it.");
            }

            int menuItemId = option.CustomizationGroup.MenuItemId;
            string optionName = option.Name;

            _context.CustomizationOptions.Remove(option);
            _context.SaveChanges();

            _logService.AddLog(userId, "Customization Option Deleted", $"Option '{optionName}' was deleted.");

            return RedirectToAction("ManageCustomizations", new { id = menuItemId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCustomizationGroup(int id)
        {
            int userId = GetCurrentUserId();
            var catererProfile = GetCurrentCatererProfile(userId);

            var group = _context.CustomizationGroups
                .Include(g => g.MenuItem)
                .FirstOrDefault(g =>
                    g.Id == id &&
                    g.MenuItem.CatererProfileId == catererProfile.Id);

            if (group == null)
            {
                return NotFound("Customization group not found or you do not have permission to delete it.");
            }

            int menuItemId = group.MenuItemId;
            string groupName = group.Name;

            _context.CustomizationGroups.Remove(group);
            _context.SaveChanges();

            _logService.AddLog(userId, "Customization Group Deleted", $"Group '{groupName}' was deleted.");

            return RedirectToAction("ManageCustomizations", new { id = menuItemId });
        }
        [HttpGet]
public IActionResult ReceivedOrders()
{
    int userId = GetCurrentUserId();
    var catererProfile = GetCurrentCatererProfile(userId);

    var orders = _context.Orders
        .Include(o => o.User)
        .Include(o => o.OrderItems)
        .Where(o => o.CatererProfileId == catererProfile.Id)
        .OrderByDescending(o => o.CreatedAt)
        .ToList();

    return View(orders);
}

[HttpGet]
public IActionResult OrderDetails(int id)
{
    int userId = GetCurrentUserId();
    var catererProfile = GetCurrentCatererProfile(userId);

    var order = _context.Orders
        .Include(o => o.User)
        .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Customizations)
        .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
        .FirstOrDefault(o => o.Id == id && o.CatererProfileId == catererProfile.Id);

    if (order == null)
    {
        return NotFound("Order not found or you do not have permission to view it.");
    }

    return View(order);
}

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult UpdateOrderStatus(int id, string status)
{
    int userId = GetCurrentUserId();
    var catererProfile = GetCurrentCatererProfile(userId);

    var order = _context.Orders
        .FirstOrDefault(o => o.Id == id && o.CatererProfileId == catererProfile.Id);

    if (order == null)
    {
        return NotFound("Order not found or you do not have permission to update it.");
    }

    var allowedStatuses = new[] { "Pending", "Paid", "Preparing", "Completed", "Cancelled" };

    if (!allowedStatuses.Contains(status))
    {
        TempData["Error"] = "Invalid order status.";
        return RedirectToAction("OrderDetails", new { id });
    }

    order.Status = status;

    _context.SaveChanges();

    _logService.AddLog(
        userId,
        "Order Status Updated",
        $"Order #{order.Id} status changed to {status}."
    );

    return RedirectToAction("OrderDetails", new { id });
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

        private CatererProfile GetCurrentCatererProfile(int userId)
        {
            var catererProfile = _context.CatererProfiles
                .FirstOrDefault(c => c.UserId == userId);

            if (catererProfile == null)
            {
                throw new InvalidOperationException("Caterer profile not found.");
            }

            return catererProfile;
        }

        private string SaveMenuImage(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                throw new InvalidOperationException("Image file is required.");
            }

            if (imageFile.Length > 5 * 1024 * 1024)
            {
                throw new InvalidOperationException("File size must not exceed 5MB.");
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            string extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException("Only JPG, JPEG, PNG, and WEBP files are allowed.");
            }

            string uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "menu");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName = $"{Guid.NewGuid()}{extension}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                imageFile.CopyTo(fileStream);
            }

            return $"/images/menu/{uniqueFileName}";
        }

        private void DeleteMenuImage(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return;
            }

            string relativePath = imagePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
            string fullPath = Path.Combine(_environment.WebRootPath, relativePath);

            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }

        private void GenerateDefaultCustomizations(int menuItemId)
        {
            // 1. Protein choice
            var proteinGroup = new CustomizationGroup { MenuItemId = menuItemId, Name = "Protein choice", SelectionType = "Single", IsRequired = true, MinSelection = 1, MaxSelection = 1, DisplayOrder = 1 };
            _context.CustomizationGroups.Add(proteinGroup);
            _context.SaveChanges();
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = proteinGroup.Id, Name = "Grilled Chicken", PriceModifier = 0, DisplayOrder = 1, IsAvailable = true });
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = proteinGroup.Id, Name = "Beef", PriceModifier = 50, DisplayOrder = 2, IsAvailable = true });
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = proteinGroup.Id, Name = "Vegan Falafel", PriceModifier = 0, DisplayOrder = 3, IsAvailable = true });

            // 2. Drink choice
            var drinkGroup = new CustomizationGroup { MenuItemId = menuItemId, Name = "Drink choice", SelectionType = "Single", IsRequired = false, MinSelection = 0, MaxSelection = 1, DisplayOrder = 2 };
            _context.CustomizationGroups.Add(drinkGroup);
            _context.SaveChanges();
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = drinkGroup.Id, Name = "Detox Drink", PriceModifier = 0, DisplayOrder = 1, IsAvailable = true });
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = drinkGroup.Id, Name = "Fresh Juice", PriceModifier = 20, DisplayOrder = 2, IsAvailable = true });
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = drinkGroup.Id, Name = "Ayran", PriceModifier = 0, DisplayOrder = 3, IsAvailable = true });

            // 3. Sauce choice
            var sauceGroup = new CustomizationGroup { MenuItemId = menuItemId, Name = "Sauce choice", SelectionType = "Multiple", IsRequired = false, MinSelection = 0, MaxSelection = 3, DisplayOrder = 3 };
            _context.CustomizationGroups.Add(sauceGroup);
            _context.SaveChanges();
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = sauceGroup.Id, Name = "Yogurt Sauce", PriceModifier = 0, DisplayOrder = 1, IsAvailable = true });
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = sauceGroup.Id, Name = "Ranch Sauce", PriceModifier = 10, DisplayOrder = 2, IsAvailable = true });
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = sauceGroup.Id, Name = "Spicy Sauce", PriceModifier = 10, DisplayOrder = 3, IsAvailable = true });

            // 4. Remove ingredients
            var removeGroup = new CustomizationGroup { MenuItemId = menuItemId, Name = "Remove ingredients", SelectionType = "Multiple", IsRequired = false, MinSelection = 0, MaxSelection = 4, DisplayOrder = 4 };
            _context.CustomizationGroups.Add(removeGroup);
            _context.SaveChanges();
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = removeGroup.Id, Name = "No Onion", PriceModifier = 0, DisplayOrder = 1, IsAvailable = true });
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = removeGroup.Id, Name = "No Tomato", PriceModifier = 0, DisplayOrder = 2, IsAvailable = true });
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = removeGroup.Id, Name = "No Salt", PriceModifier = 0, DisplayOrder = 3, IsAvailable = true });
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = removeGroup.Id, Name = "No Oil", PriceModifier = 0, DisplayOrder = 4, IsAvailable = true });

            // 5. Extra additions
            var extraGroup = new CustomizationGroup { MenuItemId = menuItemId, Name = "Extra additions", SelectionType = "Multiple", IsRequired = false, MinSelection = 0, MaxSelection = 3, DisplayOrder = 5 };
            _context.CustomizationGroups.Add(extraGroup);
            _context.SaveChanges();
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = extraGroup.Id, Name = "Extra Cheese", PriceModifier = 15, DisplayOrder = 1, IsAvailable = true });
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = extraGroup.Id, Name = "Extra Meat", PriceModifier = 35, DisplayOrder = 2, IsAvailable = true });
            _context.CustomizationOptions.Add(new CustomizationOption { CustomizationGroupId = extraGroup.Id, Name = "Avocado", PriceModifier = 25, DisplayOrder = 3, IsAvailable = true });

            _context.SaveChanges();
        }
    }
}