using System.ComponentModel.DataAnnotations;

namespace Catering.Web.ViewModels
{
    public class LocationViewModel
    {
        [StringLength(300)]
        public string? Address { get; set; }

        [Required]
        [Range(-90, 90)]
        public double Latitude { get; set; }

        [Required]
        [Range(-180, 180)]
        public double Longitude { get; set; }

        public string Role { get; set; } = "";
    }
}