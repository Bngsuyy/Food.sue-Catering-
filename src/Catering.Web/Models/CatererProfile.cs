using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class CatererProfile
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [StringLength(150)]
        public string BusinessName { get; set; } = "";

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }
        public decimal AverageRating {get;set;}

        public int TotalOrders {get;set;}

        public decimal RevenueSimulation {get;set;}

        public string? BannerImagePath {get;set;}

        public string? BusinessHours {get;set;}

        [StringLength(30)]
        public string? Phone { get; set; }

        public string? LogoPath { get; set; }

        public bool IsApproved { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ApplicationUser User { get; set; } = null!;

        public List<MenuItem> MenuItems { get; set; } = new();

        public List<Order> Orders { get; set; } = new();

        public List<Rating> Ratings { get; set; } = new();
    }
}