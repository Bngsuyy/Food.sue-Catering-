using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class CartItemCustomization
    {
        public int Id { get; set; }

        public int CartItemId { get; set; }

        public int CustomizationOptionId { get; set; }

        [Required]
        [StringLength(100)]
        public string OptionNameSnapshot { get; set; } = "";

        public decimal PriceModifierSnapshot { get; set; } = 0;

        public CartItem CartItem { get; set; } = null!;

        public CustomizationOption CustomizationOption { get; set; } = null!;
    }
}