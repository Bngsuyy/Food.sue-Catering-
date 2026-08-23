using Catering.Web.Data;
using Catering.Web.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Catering.Web.Services
{
    public class ChatService
    {
        private readonly AppDbContext _context;
        private readonly LocationDistanceService _locationDistanceService;

        public ChatService(AppDbContext context, LocationDistanceService locationDistanceService)
        {
            _context = context;
            _locationDistanceService = locationDistanceService;
        }

        public async Task<string> ProcessMessageAsync(string message, int? userId)
        {
            string msg = message.ToLowerInvariant();

            // Order support
            if (msg.Contains("where is my order") || msg.Contains("latest order") || msg.Contains("my order") || msg.Contains("status"))
            {
                if (!userId.HasValue)
                    return "Please log in to check your order status.";

                var latestOrder = await _context.Orders
                    .Include(o => o.CatererProfile)
                    .Where(o => o.UserId == userId.Value)
                    .OrderByDescending(o => o.CreatedAt)
                    .FirstOrDefaultAsync();

                if (latestOrder == null)
                    return "You haven't placed any orders yet.";

                if (msg.Contains("explain order status") || msg.Contains("explain status"))
                {
                    return "Here are the order statuses:<br>" +
                           "<b>Pending:</b> Your order is received but not yet processed.<br>" +
                           "<b>Paid:</b> Your payment is successful.<br>" +
                           "<b>Preparing:</b> The caterer is preparing your order.<br>" +
                           "<b>Completed:</b> Your order has been delivered/finished.<br>" +
                           "<b>Cancelled:</b> The order was cancelled.";
                }

                return $"Your latest order <b>#{latestOrder.Id}</b> from {latestOrder.CatererProfile.BusinessName} is currently <b>{latestOrder.Status}</b>.";
            }

            // Platform help
            if (msg.Contains("payment"))
                return "Payment on Food.sue is simulated for this demo. When you checkout, your cart will be processed securely using an atomic database transaction. You don't need a real credit card!";
            if (msg.Contains("customization"))
                return "Caterers define dynamic customization options (like Protein, Sauce, Extras). When you order, you select these options, and the extra costs are automatically added to your subtotal.";
            if (msg.Contains("rating"))
                return "After your order is 'Completed', you can rate both the menu item and the caterer. You can only rate an order once.";
            if (msg.Contains("video call"))
                return "Food.sue features a WebRTC-based Live Video Call system. After an order is completed, both you and the caterer can join a dedicated room to discuss the catering details live!";

            // People/Packages
            if (msg.Contains("people"))
            {
                var match = Regex.Match(msg, @"(\d+)\s*people");
                string count = match.Success ? match.Groups[1].Value : "many";
                return $"For {count} people, I recommend our <b>Executive Meeting Catering Package</b> and <b>Corporate Wellness Lunch Package</b>. You can also explore our high-capacity caterers!";
            }
            if (msg.Contains("meeting") || msg.Contains("office") || msg.Contains("corporate"))
                return "For office events and meetings, I highly recommend our <b>Corporate Lunch Packages</b> or <b>Executive Meeting Packages</b>. They are perfect for feeding large teams!";
            if (msg.Contains("sports") || msg.Contains("team"))
                return "For sports teams, you need high protein and low fat! Ask me for 'high protein meals' or 'low calorie options' to see the best fits.";

            // Caterer guidance
            if (msg.Contains("near me") || msg.Contains("closest"))
            {
                if (!userId.HasValue) return "Please log in and ensure your location is set so I can find caterers near you.";
                
                var user = await _context.Users.FindAsync(userId.Value);
                if (user?.Latitude == null || user?.Longitude == null)
                    return "Your location is not set. Please update your profile to find nearby caterers.";

                var closestCaterers = await _context.CatererProfiles
                    .Where(c => c.IsApproved && c.Latitude.HasValue && c.Longitude.HasValue)
                    .ToListAsync();

                var near = closestCaterers.Where(c =>
                    _locationDistanceService.GetDistanceKmByCoordinates(
                        user.Latitude.Value,
                        user.Longitude.Value,
                        c.Latitude.GetValueOrDefault(),
                        c.Longitude.GetValueOrDefault()) <= _locationDistanceService.MaxDistanceKm)
                    .Take(3).ToList();

                if (!near.Any()) return "Sorry, there are no caterers in your delivery area right now.";
                
                return "Here are caterers near you:<br>" + string.Join("<br>", near.Select(c => $"- <b>{c.BusinessName}</b>"));
            }
            if (msg.Contains("caterer") && (msg.Contains("best") || msg.Contains("choose") || msg.Contains("recommend")))
            {
                var topCaterers = await _context.Ratings
                    .GroupBy(r => r.CatererProfile)
                    .Select(g => new { Caterer = g.Key.BusinessName, Avg = g.Average(x => x.CatererRating) })
                    .OrderByDescending(x => x.Avg)
                    .Take(3)
                    .ToListAsync();
                    
                if (!topCaterers.Any()) return "Our most popular caterer right now is <b>Healthy Bites Co</b>!";
                return "Here are our highest-rated caterers:<br>" + string.Join("<br>", topCaterers.Select(c => $"- <b>{c.Caterer}</b> ({c.Avg:F1} ⭐)"));
            }

            // Menu assistance
            if (msg.Contains("protein") && (msg.Contains("high") || msg.Contains("highest")))
            {
                var proteinMeals = await _context.MenuItems.Where(m => m.IsAvailable).OrderByDescending(m => m.Protein).Take(3).ToListAsync();
                if (!proteinMeals.Any()) return "I couldn't find any high protein meals right now.";
                return "Here are our highest protein meals:<br>" + string.Join("<br>", proteinMeals.Select(m => $"- <b>{m.Name}</b> ({m.Protein}g protein)"));
            }
            if (msg.Contains("vegan") || msg.Contains("vegetarian"))
            {
                var veganMeals = await _context.MenuItems.Where(m => m.IsAvailable && (m.Name.Contains("Vegan") || m.Name.Contains("Vegetarian") || m.IsVegan)).Take(3).ToListAsync();
                if (!veganMeals.Any()) return "Here are some great options: <b>Vegan Falafel Bowl</b> and <b>Plant-based Burger</b>!";
                return "Here are our top vegan options:<br>" + string.Join("<br>", veganMeals.Select(m => $"- <b>{m.Name}</b>"));
            }
            if (msg.Contains("healthy") || msg.Contains("low calorie"))
            {
                var lowCal = await _context.MenuItems.Where(m => m.IsAvailable && m.Calories > 0).OrderBy(m => m.Calories).Take(3).ToListAsync();
                if (!lowCal.Any()) return "All our meals focus on healthy ingredients. Try our fresh salads!";
                return "Here are our lowest calorie meals:<br>" + string.Join("<br>", lowCal.Select(m => $"- <b>{m.Name}</b> ({m.Calories} kcal)"));
            }
            if (msg.Contains("breakfast") || msg.Contains("lunch"))
            {
                var meals = await _context.MenuItems.Where(m => m.IsAvailable && m.Category == MenuCategory.LunchBoxes).Take(3).ToListAsync();
                if (!meals.Any()) return "We recommend the <b>Corporate Wellness Lunch</b>.";
                return "Try these lunch & breakfast options:<br>" + string.Join("<br>", meals.Select(m => $"- <b>{m.Name}</b>"));
            }
            if (msg.Contains("dinner"))
            {
                var meals = await _context.MenuItems.Where(m => m.IsAvailable && m.Category == MenuCategory.MealPrepPackages).Take(3).ToListAsync();
                if (!meals.Any()) return "We recommend the <b>Executive Dinner Package</b>.";
                return "Try these dinner options:<br>" + string.Join("<br>", meals.Select(m => $"- <b>{m.Name}</b>"));
            }

            // Default
            return "I am the Food.sue AI Assistant! 🍲<br>You can ask me to recommend healthy meals, check your order status, suggest office packages, or explain how features like payments or video calls work.";
        }
    }
}
