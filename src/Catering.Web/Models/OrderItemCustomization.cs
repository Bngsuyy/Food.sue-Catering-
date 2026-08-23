using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class OrderItemCustomization
    {
        public int Id { get; set; }

        public int OrderItemId { get; set; }

        public int CustomizationOptionId { get; set; }

        [Required]
        [StringLength(100)]
        public string OptionNameSnapshot { get; set; } = "";

        public decimal PriceModifierSnapshot { get; set; } = 0;

        public OrderItem OrderItem { get; set; } = null!;

        public CustomizationOption CustomizationOption { get; set; } = null!;
    }
}