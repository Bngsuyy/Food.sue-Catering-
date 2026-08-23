using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class MenuItem
    {
        public int Id { get; set; }

        public int CatererProfileId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [Required]
        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = "";

        public string ImagePath { get; set; } = "";
        // Full project requirement: image upload must be mandatory.

        [Required]
        public MenuCategory Category { get; set; }

        [Range(0, 5000)]
        public int? Calories { get; set; }

        [Range(0, 300)]
        public int? Protein { get; set; }

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public CatererProfile CatererProfile { get; set; } = null!;

        public List<MenuItemTag> MenuItemTags { get; set; } = new();

        public List<CustomizationGroup> CustomizationGroups { get; set; } = new();

        public List<CartItem> CartItems { get; set; } = new();
        public int? Carbs {get;set;}
        public int? Fat {get;set;}
        public int? Fiber {get;set;}
        public int? Sodium {get;set;}

        public bool IsVegan {get;set;}
        public bool IsGlutenFree {get;set;}
        public bool IsHighProtein {get;set;}
        public bool IsLowCarb {get;set;}
        

        public List<OrderItem> OrderItems { get; set; } = new();

        public List<Rating> Ratings { get; set; } = new();
    }
}