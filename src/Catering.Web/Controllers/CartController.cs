using System.Security.Claims;
using Catering.Web.Data;
using Catering.Web.Models;
using Catering.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catering.Web.Controllers
{
    [Authorize(Roles = "User")]
    public class CartController : Controller
    {
        private readonly AppDbContext _context;
        private readonly LogService _logService;
        private readonly LocationDistanceService _locationDistanceService;

        public CartController(AppDbContext context, LogService logService, LocationDistanceService locationDistanceService)
        {
            _context = context;
            _logService = logService;
            _locationDistanceService = locationDistanceService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            int userId = GetCurrentUserId();

            var cart = _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.MenuItem)
                        .ThenInclude(mi => mi.CatererProfile)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Customizations)
                .FirstOrDefault(c => c.UserId == userId);

            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToCart(int menuItemId, int quantity, int guestCount, List<int>? selectedOptionIds)
        {
            int userId = GetCurrentUserId();

            if (quantity < 1)
            {
                quantity = 1;
            }

            if (quantity > 99)
            {
                quantity = 99;
            }

            if (guestCount < 1)
            {
                guestCount = 1;
            }

            selectedOptionIds ??= new List<int>();

            var menuItem = _context.MenuItems
                .Include(m => m.CustomizationGroups)
                    .ThenInclude(g => g.Options)
                .Include(m => m.CatererProfile)
                .FirstOrDefault(m => m.Id == menuItemId && m.IsAvailable);

            if (menuItem == null || !menuItem.CatererProfile.IsApproved)
            {
                return NotFound("Menu item not found or caterer is currently unavailable.");
            }

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user != null && user.Latitude.HasValue && user.Longitude.HasValue &&
                menuItem.CatererProfile.Latitude.HasValue && menuItem.CatererProfile.Longitude.HasValue)
            {
                double distanceKm = _locationDistanceService.GetDistanceKmByCoordinates(
                    user.Latitude.Value,
                    user.Longitude.Value,
                    menuItem.CatererProfile.Latitude.Value,
                    menuItem.CatererProfile.Longitude.Value
                );

                if (distanceKm > _locationDistanceService.MaxDistanceKm)
                {
                    TempData["Error"] = "This caterer is outside your delivery area.";
                    return RedirectToAction("Details", "Home", new { id = menuItemId });
                }
            }

            var selectedOptions = _context.CustomizationOptions
                .Include(o => o.CustomizationGroup)
                .Where(o => selectedOptionIds.Contains(o.Id) && o.IsAvailable)
                .ToList();

            bool isValid = ValidateCustomizationSelection(menuItem, selectedOptions);

            if (!isValid)
            {
                TempData["Error"] = "Please select valid customization options.";
                return RedirectToAction("Details", "Home", new { id = menuItemId });
            }

            var cart = _context.Carts
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId
                };

                _context.Carts.Add(cart);
                _context.SaveChanges();
            }

            decimal customizationTotal = selectedOptions.Sum(o => o.PriceModifier);
            decimal subtotal = (menuItem.Price + customizationTotal) * quantity * guestCount;

            var cartItem = new CartItem
            {
                CartId = cart.Id,
                MenuItemId = menuItem.Id,
                Quantity = quantity,
                GuestCount = guestCount,
                UnitPriceSnapshot = menuItem.Price,
                CustomizationTotal = customizationTotal,
                Subtotal = subtotal
            };

            _context.CartItems.Add(cartItem);
            _context.SaveChanges();

            foreach (var option in selectedOptions)
            {
                var cartItemCustomization = new CartItemCustomization
                {
                    CartItemId = cartItem.Id,
                    CustomizationOptionId = option.Id,
                    OptionNameSnapshot = option.Name,
                    PriceModifierSnapshot = option.PriceModifier
                };

                _context.CartItemCustomizations.Add(cartItemCustomization);
            }

            _context.SaveChanges();

            _logService.AddLog(userId, "Cart Item Added", $"Menu item '{menuItem.Name}' added to cart.");

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IncreaseQuantity(int cartItemId)
        {
            int userId = GetCurrentUserId();

            var item = _context.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefault(ci => ci.Id == cartItemId && ci.Cart.UserId == userId);

            if (item != null)
            {
                item.Quantity++;
                RecalculateCartItem(item);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DecreaseQuantity(int cartItemId)
        {
            int userId = GetCurrentUserId();

            var item = _context.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefault(ci => ci.Id == cartItemId && ci.Cart.UserId == userId);

            if (item != null)
            {
                item.Quantity--;

                if (item.Quantity <= 0)
                {
                    _context.CartItems.Remove(item);
                }
                else
                {
                    RecalculateCartItem(item);
                }

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int cartItemId)
        {
            int userId = GetCurrentUserId();

            var item = _context.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefault(ci => ci.Id == cartItemId && ci.Cart.UserId == userId);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                _context.SaveChanges();

                _logService.AddLog(userId, "Cart Item Removed", $"Cart item #{cartItemId} was removed.");
            }

            return RedirectToAction("Index");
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

        private void RecalculateCartItem(CartItem item)
        {
            item.Subtotal = (item.UnitPriceSnapshot + item.CustomizationTotal) * item.Quantity * item.GuestCount;
        }

        private bool ValidateCustomizationSelection(MenuItem menuItem, List<CustomizationOption> selectedOptions)
        {
            foreach (var group in menuItem.CustomizationGroups)
            {
                var selectedCount = selectedOptions.Count(o => o.CustomizationGroupId == group.Id);

                if (group.IsRequired && selectedCount < group.MinSelection)
                {
                    return false;
                }

                if (selectedCount < group.MinSelection)
                {
                    return false;
                }

                if (selectedCount > group.MaxSelection)
                {
                    return false;
                }

                if (group.SelectionType == "Single" && selectedCount > 1)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
