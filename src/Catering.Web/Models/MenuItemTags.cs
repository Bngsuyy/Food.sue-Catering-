namespace Catering.Web.Models
{
    public class MenuItemTag
    {
        public int MenuItemId { get; set; }

        public int MenuTagId { get; set; }

        public MenuItem MenuItem { get; set; } = null!;

        public MenuTag MenuTag { get; set; } = null!;
    }
}