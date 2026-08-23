using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class EmailLog
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        public ApplicationUser? User { get; set; }

        public int? OrderId { get; set; }

        public Order? Order { get; set; }

        [Required]
        [MaxLength(200)]
        public string RecipientEmail { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Sent";

        [MaxLength(1000)]
        public string? ErrorMessage { get; set; }

        public string? Body { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}