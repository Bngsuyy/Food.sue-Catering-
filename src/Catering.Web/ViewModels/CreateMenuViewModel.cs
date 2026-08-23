using System.ComponentModel.DataAnnotations;
using Catering.Web.Models;
using Microsoft.AspNetCore.Http;

namespace Catering.Web.ViewModels
{
    public class CreateMenuViewModel
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [Required]
        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = "";

        [Required]
        public MenuCategory Category { get; set; }

        [Range(0, 5000)]
        public int? Calories { get; set; }

        [Range(0, 300)]
        public int? Protein { get; set; }

        [Required]
        public IFormFile? ImageFile { get; set; }
    }
}