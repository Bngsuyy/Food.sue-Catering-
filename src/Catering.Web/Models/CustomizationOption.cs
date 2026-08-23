using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class CustomizationOption
    {
        public int Id { get; set; }

        public int CustomizationGroupId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        public decimal PriceModifier { get; set; } = 0;

        public bool IsDefault { get; set; } = false;

        public bool IsAvailable { get; set; } = true;

        public int DisplayOrder { get; set; } = 0;

        public CustomizationGroup CustomizationGroup { get; set; } = null!;
    }
}