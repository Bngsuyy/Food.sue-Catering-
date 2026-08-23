using Microsoft.AspNetCore.Mvc.Rendering;

namespace Catering.Web.ViewModels
{
    public class HomeFilterViewModel
    {
        public string? District { get; set; }
        public string? Category { get; set; }
        public string? Calories { get; set; }
        public string? Protein { get; set; }
        public string? Rating { get; set; }
        public int? CatererId { get; set; }
        public string? SearchQuery { get; set; }

        public List<MenuItemCardViewModel> MenuItems { get; set; } = new();

        public List<string> AvailableDistricts { get; set; } = new();
        public List<SelectListItem> AvailableCaterers { get; set; } = new();
    }
}
