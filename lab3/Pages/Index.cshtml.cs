using lab3.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    private readonly UserManager<AppUser> _userManager;

    public IndexModel(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public List<AppUser> Users { get; set; } = new();

    // Mevcut grade array'lerin burada kalır:
    public string[] StudentNames  = { "Ali", "Ayşe", "Mehmet" };
    public int[]    MidtermGrades = { 70, 85, 60 };
    public int[]    FinalGrades   = { 80, 90, 75 };
    public string[] LetterGrades  = { "BB", "AA", "CB" };

    public async Task OnGetAsync()
    {
        Users = _userManager.Users.ToList();  // DB'den tüm kullanıcıları çek
    }
}