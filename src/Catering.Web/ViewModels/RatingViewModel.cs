using System.ComponentModel.DataAnnotations;

namespace Catering.Web.ViewModels
{
    public class RatingViewModel
    {
        public int OrderId { get; set; }

        public int OrderItemId { get; set; }

        public int MenuItemId { get; set; }

        public int CatererProfileId { get; set; }

        public string MenuItemName { get; set; } = "";

        public string CatererName { get; set; } = "";

        [Range(1, 5)]
        public int MenuRating { get; set; } = 5;

        [Range(1, 5)]
        public int CatererRating { get; set; } = 5;

        [StringLength(1000)]
        public string? Comment { get; set; }
    }
}