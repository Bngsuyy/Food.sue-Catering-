using System.ComponentModel.DataAnnotations;

namespace Catering.Web.Models
{
    public class ApplicationUser
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        [Required]
        [StringLength(30)]
        public string Role { get; set; } = "User";
        // Roles: Admin, Caterer, User

        [StringLength(30)]
        public string? PhoneNumber { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // ── 2FA / OTP ──────────────────────────────────────────
        public string? OtpCode { get; set; }

        public DateTime? OtpExpiresAt { get; set; }

        // ── Login attempt limit ─────────────────────────────────
        public int FailedLoginCount { get; set; } = 0;

        public DateTime? LockedUntil { get; set; }
        // ───────────────────────────────────────────────────────

        public List<Cart> Carts { get; set; } = new();

        public CatererProfile? CatererProfile { get; set; }

        public List<Order> Orders { get; set; } = new();

        public List<Rating> Ratings { get; set; } = new();
    }
}
