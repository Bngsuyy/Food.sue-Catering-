using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int MenuItemId { get; set; }

        [Required]
        [StringLength(100)]
        public string MenuItemNameSnapshot { get; set; } = "";

        public decimal UnitPrice { get; set; }

        public decimal CustomizationTotal { get; set; } = 0;

        [Range(1, 100)]
        public int Quantity { get; set; }

        [Range(1, 1000)]
        public int GuestCount { get; set; } = 1;

        public decimal Subtotal { get; set; }

        public Order Order { get; set; } = null!;

        public MenuItem MenuItem { get; set; } = null!;

        public List<OrderItemCustomization> Customizations { get; set; } = new();

        public List<Rating> Ratings { get; set; } = new();
    }
}