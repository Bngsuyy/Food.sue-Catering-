using Microsoft.AspNetCore.Identity;
namespace lab3.Models;

public class AppUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName  { get; set; }
    public byte[]? ProfilePhoto            { get; set; }
    public string? ProfilePhotoContentType { get; set; }
}
