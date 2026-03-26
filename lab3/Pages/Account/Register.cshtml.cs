using System.ComponentModel.DataAnnotations;
using lab3.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace lab3.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly UserManager<AppUser>   _um;
    private readonly SignInManager<AppUser> _sm;
    private readonly IWebHostEnvironment    _env;

    public RegisterModel(UserManager<AppUser> um, SignInManager<AppUser> sm, IWebHostEnvironment env)
    {
        _um = um; _sm = sm; _env = env;
    }

    [BindProperty] public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required][StringLength(30, MinimumLength = 3)] public string UserName { get; set; } = string.Empty;
        [Required] public string FirstName { get; set; } = string.Empty;
        [Required] public string LastName  { get; set; } = string.Empty;
        [Required][EmailAddress] public string Email { get; set; } = string.Empty;
        [Required][StringLength(100, MinimumLength = 6)][DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
        [Required][DataType(DataType.Password)][Compare("Password", ErrorMessage = "Sifreler eslesmiyor.")] public string ConfirmPassword { get; set; } = string.Empty;
        public IFormFile? ProfilePhoto { get; set; }
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var user = new AppUser
        {
            UserName  = Input.UserName,
            Email     = Input.Email,
            FirstName = Input.FirstName,
            LastName  = Input.LastName
        };

        // Fotoğrafı wwwroot/uploads/ altına kaydet
        if (Input.ProfilePhoto is { Length: > 0 })
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueName = $"{Guid.NewGuid()}_{Path.GetFileName(Input.ProfilePhoto.FileName)}";
            var filePath   = Path.Combine(uploadsFolder, uniqueName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await Input.ProfilePhoto.CopyToAsync(stream);

            user.ProfilePhotoPath = $"/uploads/{uniqueName}";
        }

        var result = await _um.CreateAsync(user, Input.Password);
        if (result.Succeeded) { await _sm.SignInAsync(user, false); return RedirectToPage("/Index"); }
        foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
        return Page();
    }
}