using lab3.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace lab3.Pages.Account;

public class LogoutModel : PageModel
{
    private readonly SignInManager<AppUser> _sm;
    public LogoutModel(SignInManager<AppUser> sm) => _sm = sm;
    public async Task<IActionResult> OnPostAsync()
    {
        await _sm.SignOutAsync();
        return RedirectToPage("/Account/Login");
    }
}
