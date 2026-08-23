namespace Catering.Web.Models
{
    public class FavoriteMenu
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public ApplicationUser User { get; set; } = null!;

        public int MenuItemId { get; set; }

        public MenuItem MenuItem { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}