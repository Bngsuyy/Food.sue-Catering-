using System.ComponentModel.DataAnnotations;

namespace Catering.Web.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = "";

        [Required]
        [DataType(DataType.Password)]
        [MinLength(6)]
        public string Password { get; set; } = "";

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";

        [Required]
        public string Role { get; set; } = "User";

        [StringLength(150)]
        public string? BusinessName { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        [StringLength(30)]
        public string? PhoneNumber { get; set; }
    }
}