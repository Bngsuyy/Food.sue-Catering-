using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public int CallSessionId { get; set; }
        public CallSession CallSession { get; set; } = null!;

        public int SenderUserId { get; set; }
        public ApplicationUser SenderUser { get; set; } = null!;

        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = "";

        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}