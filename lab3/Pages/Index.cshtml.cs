using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace lab3.Pages;

public class IndexModel : PageModel
{
    public string[] StudentNames { get; set; } = {};
    public int[] MidtermGrades { get; set; } = {};
    public int[] FinalGrades { get; set; } = {};
    public string[] LetterGrades { get; set; } = {};

    public void OnGet()
    {
        StudentNames = new[] { "Ayşe", "Mehmet", "Zeynep" };
        MidtermGrades = new[] { 70, 55, 90 };
        FinalGrades = new[] { 80, 60, 75 };
        LetterGrades = new[] { "-", "-", "-" };
    }
}