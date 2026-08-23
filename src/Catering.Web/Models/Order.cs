using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public string DeliveryAddress { get; set; } = "";

        public DateTime? CompletedAt { get; set; }

        public DateTime? PaidAt { get; set; }

        public string OrderNumber { get; set; } = "";

        public int CatererProfileId { get; set; }

        public decimal TotalPrice { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pending";
        // Examples: Pending, Paid, Preparing, Completed, Cancelled

        [Required]
        [StringLength(30)]
        public string PaymentStatus { get; set; } = "Unpaid";
        // Examples: Unpaid, Paid, Failed

        public string? ReceiptPath { get; set; }

        public string? AgreementPdfPath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ApplicationUser User { get; set; } = null!;

        public CatererProfile CatererProfile { get; set; } = null!;

        public List<OrderItem> OrderItems { get; set; } = new();

        public List<Rating> Ratings { get; set; } = new();
    }
}
