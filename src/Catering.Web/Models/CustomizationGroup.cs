using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class CustomizationGroup
    {
        public int Id { get; set; }

        public int MenuItemId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [Required]
        [StringLength(30)]
        public string SelectionType { get; set; } = "Multiple";
        // Examples: Single, Multiple, Boolean

        public bool IsRequired { get; set; } = false;

        public int MinSelection { get; set; } = 0;

        public int MaxSelection { get; set; } = 1;

        public int DisplayOrder { get; set; } = 0;

        public MenuItem MenuItem { get; set; } = null!;

        public List<CustomizationOption> Options { get; set; } = new();
    }
}