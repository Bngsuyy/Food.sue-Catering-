namespace Catering.Web.Models
{
    public class FavoriteCaterer
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public ApplicationUser User { get; set; } = null!;

        public int CatererProfileId { get; set; }

        public CatererProfile CatererProfile { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}