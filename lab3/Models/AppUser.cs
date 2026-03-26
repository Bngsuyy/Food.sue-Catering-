using Microsoft.AspNetCore.Identity;

namespace lab3.Models
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName  { get; set; } = string.Empty;

        public string? ProfilePhotoPath { get; set; } 
    }
}