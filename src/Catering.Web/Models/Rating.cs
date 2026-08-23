using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class Rating
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int OrderItemId { get; set; }

        public int UserId { get; set; }
        public bool IsVerifiedPurchase {get;set;}

        public int MenuItemId { get; set; }

        public int CatererProfileId { get; set; }

        [Range(1, 5)]
        public int MenuRating { get; set; }

        [Range(1, 5)]
        public int CatererRating { get; set; }

        [StringLength(1000)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Order Order { get; set; } = null!;

        public OrderItem OrderItem { get; set; } = null!;

        public ApplicationUser User { get; set; } = null!;

        public MenuItem MenuItem { get; set; } = null!;

        public CatererProfile CatererProfile { get; set; } = null!;
    }
}