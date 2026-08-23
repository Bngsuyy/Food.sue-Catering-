using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class SystemLog
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string Action { get; set; } = "";

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = "";

        [Required]
        [StringLength(30)]
        public string Level { get; set; } = "Info";
        // Examples: Info, Warning, Error, Critical

        [StringLength(100)]
        public string? IpAddress { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ApplicationUser? User { get; set; }
    }
}