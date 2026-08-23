using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class CallSession
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public int UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public int CatererProfileId { get; set; }
        public CatererProfile CatererProfile { get; set; } = null!;

        [StringLength(100)]
        public string RoomName { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public List<ChatMessage> Messages { get; set; } = new();
    }
}