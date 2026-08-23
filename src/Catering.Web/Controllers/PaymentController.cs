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
    public class PaymentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly LogService _logService;
        private readonly EmailService _emailService;

        public PaymentController(
            AppDbContext context,
            LogService logService,
            EmailService emailService)
        {
            _context = context;
            _logService = logService;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            int userId = GetCurrentUserId();

            var cart = GetUserCart(userId);

            if (cart == null || !cart.CartItems.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            var model = new PaymentViewModel
            {
                TotalAmount = cart.CartItems.Sum(i => i.Subtotal)
            };

            ViewBag.Cart = cart;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(PaymentViewModel model)
        {
            int userId = GetCurrentUserId();

            var cart = GetUserCart(userId);

            if (cart == null || !cart.CartItems.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            decimal totalAmount = cart.CartItems.Sum(i => i.Subtotal);

            model.TotalAmount = totalAmount;
            ViewBag.Cart = cart;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!IsValidExpirationDate(model.ExpirationDate))
            {
                ModelState.AddModelError("ExpirationDate", "Expiration date must be in MM/YY format.");
                return View(model);
            }

            string cleanCardNumber = (model.CardNumber ?? "").Replace(" ", "").Trim();

            if (cleanCardNumber.Length < 4)
            {
                ModelState.AddModelError("CardNumber", "Card number is invalid.");
                return View(model);
            }

            string cardLastFourDigits = cleanCardNumber[^4..];

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var groupedItems = cart.CartItems
                    .GroupBy(i => i.MenuItem.CatererProfileId)
                    .ToList();

                foreach (var group in groupedItems)
                {
                    var order = new Order
                    {
                        UserId = userId,
                        CatererProfileId = group.Key,
                        TotalPrice = group.Sum(i => i.Subtotal),
                        Status = "Paid",
                        PaymentStatus = "Paid",
                        PaidAt = DateTime.Now,
                        DeliveryAddress = cart.User.Address ?? "Unknown",
                        OrderNumber = $"FS-{DateTime.Now:yyyy}-{Guid.NewGuid().ToString()[..6].ToUpper()}",
                        CreatedAt = DateTime.Now
                    };

                    _context.Orders.Add(order);
                    _context.SaveChanges();

                    foreach (var cartItem in group)
                    {
                        var orderItem = new OrderItem
                        {
                            OrderId = order.Id,
                            MenuItemId = cartItem.MenuItemId,
                            MenuItemNameSnapshot = cartItem.MenuItem.Name,
                            UnitPrice = cartItem.UnitPriceSnapshot,
                            CustomizationTotal = cartItem.CustomizationTotal,
                            Quantity = cartItem.Quantity,
                            GuestCount = cartItem.GuestCount,
                            Subtotal = cartItem.Subtotal
                        };

                        _context.OrderItems.Add(orderItem);
                        _context.SaveChanges();

                        foreach (var customization in cartItem.Customizations)
                        {
                            var orderCustomization = new OrderItemCustomization
                            {
                                OrderItemId = orderItem.Id,
                                CustomizationOptionId = customization.CustomizationOptionId,
                                OptionNameSnapshot = customization.OptionNameSnapshot,
                                PriceModifierSnapshot = customization.PriceModifierSnapshot
                            };

                            _context.OrderItemCustomizations.Add(orderCustomization);
                        }

                        _context.SaveChanges();
                    }

                    _context.PaymentTransactions.Add(new PaymentTransaction
                    {
                        OrderId = order.Id,
                        UserId = userId,
                        Amount = order.TotalPrice,
                        Status = "Success",
                        PaymentMethod = "Card Simulation",
                        CardLastFourDigits = cardLastFourDigits,
                        CreatedAt = DateTime.Now
                    });

                    _context.SaveChanges();

                    CreateNotificationWithoutSave(
                        userId,
                        "Order Created",
                        $"Your order {order.OrderNumber} was created successfully."
                    );

                    _context.SaveChanges();

                    _logService.AddLog(
                        userId,
                        "Order Created",
                        $"Order {order.OrderNumber} was created after simulated payment."
                    );

                    _logService.AddLog(
                        userId,
                        "Payment",
                        $"Payment simulation succeeded for order {order.OrderNumber}. Amount: {order.TotalPrice} TL."
                    );

                    SendOrderEmails(order.Id, userId);
                }

                _context.CartItems.RemoveRange(cart.CartItems);
                _context.SaveChanges();

                _logService.AddLog(
                    userId,
                    "Payment Simulated",
                    $"User completed simulated payment. Total: {totalAmount} TL."
                );

                transaction.Commit();

                return RedirectToAction("MyOrders", "Orders");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                _logService.AddLog(
                    userId,
                    "Payment Failed",
                    $"Payment/order creation failed: {ex.Message}",
                    "Error"
                );

                ModelState.AddModelError("", "Payment could not be completed. Please try again.");
                return View(model);
            }
        }

        private void SendOrderEmails(int orderId, int userId)
        {
            var createdOrder = _context.Orders
                .Include(o => o.User)
                .Include(o => o.CatererProfile)
                    .ThenInclude(cp => cp.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Customizations)
                .FirstOrDefault(o => o.Id == orderId);

            if (createdOrder == null)
            {
                return;
            }

            string userSubject = $"Food.sue Order Confirmation {createdOrder.OrderNumber}";

            try
            {
                string userBody = _emailService.BuildOrderEmailBody(createdOrder, false);

                _emailService.SendEmail(
                    createdOrder.User.Email,
                    userSubject,
                    userBody
                );

                CreateEmailLog(
                    userId,
                    createdOrder.Id,
                    createdOrder.User.Email,
                    userSubject,
                    userBody,
                    "Sent"
                );

                _logService.AddLog(
                    userId,
                    "Email Sent",
                    $"Order confirmation email sent to user for order {createdOrder.OrderNumber}."
                );
            }
            catch (Exception ex)
            {
                CreateEmailLog(
                    userId,
                    createdOrder.Id,
                    createdOrder.User.Email,
                    userSubject,
                    null,
                    "Failed",
                    ex.Message
                );

                _logService.AddLog(
                    userId,
                    "Email Failed",
                    $"User email failed for order {createdOrder.OrderNumber}: {ex.Message}",
                    "Error"
                );
            }

            string catererEmail = createdOrder.CatererProfile.User.Email;
            string catererSubject = $"Food.sue New Order {createdOrder.OrderNumber}";

            try
            {
                string catererBody = _emailService.BuildOrderEmailBody(createdOrder, true);

                _emailService.SendEmail(
                    catererEmail,
                    catererSubject,
                    catererBody
                );

                CreateEmailLog(
                    userId,
                    createdOrder.Id,
                    catererEmail,
                    catererSubject,
                    catererBody,
                    "Sent"
                );

                CreateNotificationWithoutSave(
                    createdOrder.CatererProfile.UserId,
                    "New Order Received",
                    $"You received a new order: {createdOrder.OrderNumber}."
                );

                _context.SaveChanges();

                _logService.AddLog(
                    userId,
                    "Email Sent",
                    $"Order notification email sent to caterer for order {createdOrder.OrderNumber}."
                );
            }
            catch (Exception ex)
            {
                CreateEmailLog(
                    userId,
                    createdOrder.Id,
                    catererEmail,
                    catererSubject,
                    null,
                    "Failed",
                    ex.Message
                );

                _logService.AddLog(
                    userId,
                    "Email Failed",
                    $"Caterer email failed for order {createdOrder.OrderNumber}: {ex.Message}",
                    "Error"
                );
            }
        }

        private void CreateNotificationWithoutSave(
            int userId,
            string title,
            string message)
        {
            _context.Notifications.Add(new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = "Order",
                IsRead = false,
                CreatedAt = DateTime.Now
            });
        }

        private void CreateEmailLog(
            int userId,
            int orderId,
            string email,
            string subject,
            string? body,
            string status,
            string? error = null)
        {
            _context.EmailLogs.Add(new EmailLog
            {
                UserId = userId,
                OrderId = orderId,
                RecipientEmail = email,
                Subject = subject,
                Body = body,
                Status = status,
                ErrorMessage = error,
                CreatedAt = DateTime.Now
            });

            _context.SaveChanges();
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

        private Cart? GetUserCart(int userId)
        {
            return _context.Carts
                .Include(c => c.User)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.MenuItem)
                        .ThenInclude(mi => mi.CatererProfile)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Customizations)
                .FirstOrDefault(c => c.UserId == userId);
        }

        private bool IsValidExpirationDate(string expirationDate)
        {
            if (string.IsNullOrWhiteSpace(expirationDate))
            {
                return false;
            }

            var parts = expirationDate.Split('/');

            if (parts.Length != 2)
            {
                return false;
            }

            if (!int.TryParse(parts[0], out int month))
            {
                return false;
            }

            if (!int.TryParse(parts[1], out int year))
            {
                return false;
            }

            return month >= 1 && month <= 12 && year >= 24;
        }
    }
}