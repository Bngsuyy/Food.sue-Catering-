using System.ComponentModel.DataAnnotations;
using lab3.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace lab3.Pages.Account;

public class LoginModel : PageModel
{
    private readonly SignInManager<AppUser> _sm;
    public LoginModel(SignInManager<AppUser> sm) => _sm = sm;

    [BindProperty] public InputModel Input { get; set; } = new();
    public string ErrorMessage { get; set; } = string.Empty;

    public class InputModel
    {
        [Required][EmailAddress] public string Email { get; set; } = string.Empty;
        [Required][DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var result = await _sm.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, false);
        if (result.Succeeded) return RedirectToPage("/Index");
        ErrorMessage = "E-posta veya sifre hatali.";
        return Page();
    }
}
