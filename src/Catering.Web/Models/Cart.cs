namespace Catering.Web.Models
{
    public class Cart
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public List<CartItem> CartItems { get; set; } = new();

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}