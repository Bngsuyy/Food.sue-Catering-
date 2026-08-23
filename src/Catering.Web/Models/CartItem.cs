using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public int CartId { get; set; }

        public int MenuItemId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;

        [Range(1, 1000)]
        public int GuestCount { get; set; } = 1;

        public decimal UnitPriceSnapshot { get; set; }

        public decimal CustomizationTotal { get; set; } = 0;

        public decimal Subtotal { get; set; }

        public Cart Cart { get; set; } = null!;

        public MenuItem MenuItem { get; set; } = null!;

        public List<CartItemCustomization> Customizations { get; set; } = new();
    }
}