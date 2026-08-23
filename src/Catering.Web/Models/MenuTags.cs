using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class MenuTag
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = "";

        public List<MenuItemTag> MenuItemTags { get; set; } = new();
    }
}