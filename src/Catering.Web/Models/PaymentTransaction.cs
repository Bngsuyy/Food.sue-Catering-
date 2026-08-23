using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class PaymentTransaction
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public Order Order { get; set; } = null!;

        public int UserId { get; set; }

        public ApplicationUser User { get; set; } = null!;

        public decimal Amount { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Success";

        [MaxLength(30)]
        public string PaymentMethod { get; set; } = "Card Simulation";

        [MaxLength(20)]
        public string? CardLastFourDigits { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}