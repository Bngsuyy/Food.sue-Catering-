# Bu scripti lab3 klasöründe çalıştır:
# cd C:\Users\gkbrk\Desktop\Git\Ceng382_25-26_202311086\lab3
# .\setup.ps1

# Klasörleri oluştur
New-Item -ItemType Directory -Force -Path "Data"
New-Item -ItemType Directory -Force -Path "Models"
New-Item -ItemType Directory -Force -Path "Pages\Account"

# ── Program.cs ────────────────────────────────────────────────────────────────
@'
using lab3.Data;
using lab3.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<AppUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();
app.Run();
'@ | Set-Content -Encoding UTF8 "Program.cs"

# ── appsettings.json ──────────────────────────────────────────────────────────
@'
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=lab3Db;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
'@ | Set-Content -Encoding UTF8 "appsettings.json"

# ── Models\AppUser.cs ─────────────────────────────────────────────────────────
@'
using Microsoft.AspNetCore.Identity;
namespace lab3.Models;

public class AppUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName  { get; set; }
    public byte[]? ProfilePhoto            { get; set; }
    public string? ProfilePhotoContentType { get; set; }
}
'@ | Set-Content -Encoding UTF8 "Models\AppUser.cs"

# ── Models\ImageModel.cs ──────────────────────────────────────────────────────
@'
namespace lab3.Models;

public class ImageModel
{
    public int    Id          { get; set; }
    public string FileName    { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long   FileSize    { get; set; }
    public byte[] Data        { get; set; } = Array.Empty<byte>();
    public string? UploadedByUserId { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
'@ | Set-Content -Encoding UTF8 "Models\ImageModel.cs"

# ── Data\AppDbContext.cs ──────────────────────────────────────────────────────
@'
using lab3.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace lab3.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<ImageModel> Images { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<AppUser>().Property(u => u.ProfilePhoto).HasColumnType("varbinary(max)");
        builder.Entity<ImageModel>().Property(i => i.Data).HasColumnType("varbinary(max)");
    }
}
'@ | Set-Content -Encoding UTF8 "Data\AppDbContext.cs"

# ── Pages\_ViewImports.cshtml ─────────────────────────────────────────────────
@'
@using lab3
@using lab3.Models
@using lab3.Pages
@namespace lab3.Pages
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
'@ | Set-Content -Encoding UTF8 "Pages\_ViewImports.cshtml"

# ── Pages\_ViewStart.cshtml ───────────────────────────────────────────────────
@'
@{
    Layout = "_Layout";
}
'@ | Set-Content -Encoding UTF8 "Pages\_ViewStart.cshtml"

# ── Pages\Shared\_Layout.cshtml ───────────────────────────────────────────────
@'
@using lab3.Models
@using Microsoft.AspNetCore.Identity
@inject SignInManager<AppUser> SignInManager
@inject UserManager<AppUser>  UserManager
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@ViewData["Title"] - CENG Web Demo</title>
    <link rel="stylesheet" href="~/css/style_1.css" asp-append-version="true" />
    <link rel="stylesheet" href="~/css/auth.css"    asp-append-version="true" />
</head>
<body>
<header class="topbar">
    <div class="brand">CENG Web Demo</div>
    <nav class="topnav" aria-label="Ust Menu">
        <a class="topnav__link" asp-page="/Index">Anasayfa</a>
        <a class="topnav__link" href="#">Duyurular</a>
        <a class="topnav__link" href="#">Notlar</a>
        <a class="topnav__link" href="#">Iletisim</a>
    </nav>
    <div class="user" style="display:flex;align-items:center;gap:10px;">
        @if (SignInManager.IsSignedIn(User))
        {
            var currentUser = await UserManager.GetUserAsync(User);
            @if (currentUser?.ProfilePhoto != null)
            {
                var b64 = Convert.ToBase64String(currentUser.ProfilePhoto);
                var src = $"data:{currentUser.ProfilePhotoContentType};base64,{b64}";
                <img src="@src" style="width:34px;height:34px;border-radius:50%;object-fit:cover;border:2px solid #555;" />
            }
            <span class="user__pill">@(currentUser?.UserName ?? User.Identity!.Name)</span>
            <form method="post" asp-page="/Account/Logout" style="display:inline;">
                @Html.AntiForgeryToken()
                <button type="submit" class="logout-btn">Cikis</button>
            </form>
        }
        else
        {
            <a class="user__pill" asp-page="/Account/Login"    style="text-decoration:none;">Giris</a>
            <a class="user__pill" asp-page="/Account/Register" style="text-decoration:none;background:#2b5fd9;">Kayit</a>
        }
    </div>
</header>
<div class="layout" style="flex:1;">
    <aside class="sidebar" aria-label="Yan Menu">
        <h2 class="sidebar__title">Menu</h2>
        <a class="sidebar__link is-active" href="#">Dashboard</a>
        <a class="sidebar__link" href="#">Odevler</a>
        <a class="sidebar__link" href="#">Kaynaklar</a>
        <a class="sidebar__link" href="#">Ders Plani</a>
        <a class="sidebar__link" href="#">Ayarlar</a>
        <div class="sidebar__card">
            <h3 class="sidebar__cardTitle">Ipucu</h3>
            <p class="sidebar__cardText">Bu sayfa: header + aside + main duzenini gosterir.</p>
        </div>
    </aside>
    <main class="content">
        @RenderBody()
    </main>
</div>
<footer class="footer">
    <span>@DateTime.Now.Year CENG Web Demo</span>
</footer>
<script src="~/lib/jquery/dist/jquery.min.js"></script>
@await RenderSectionAsync("Scripts", required: false)
</body>
</html>
'@ | Set-Content -Encoding UTF8 "Pages\Shared\_Layout.cshtml"

# ── Pages\Account\Login.cshtml ────────────────────────────────────────────────
@'
@page
@model lab3.Pages.Account.LoginModel
@{ Layout = null; }
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="utf-8" />
    <title>Giris Yap</title>
    <link rel="stylesheet" href="~/css/style_1.css" />
    <link rel="stylesheet" href="~/css/auth.css" />
</head>
<body class="auth-body">
<div class="auth-wrapper"><div class="auth-card">
    <div class="auth-logo">CENG Web Demo</div>
    <h1 class="auth-title">Giris Yap</h1>
    @if (!string.IsNullOrEmpty(Model.ErrorMessage))
    { <div class="auth-alert auth-alert--error">@Model.ErrorMessage</div> }
    <form method="post">
        @Html.AntiForgeryToken()
        <div class="auth-field">
            <label class="auth-label">E-posta</label>
            <input asp-for="Input.Email" class="auth-input" placeholder="email@ornek.com" />
            <span asp-validation-for="Input.Email" class="auth-validation"></span>
        </div>
        <div class="auth-field">
            <label class="auth-label">Sifre</label>
            <div class="auth-input-wrap">
                <input asp-for="Input.Password" class="auth-input" placeholder="sifreniz" />
                <button type="button" class="auth-eye" onclick="togglePwd('Input_Password',this)">👁</button>
            </div>
            <span asp-validation-for="Input.Password" class="auth-validation"></span>
        </div>
        <div class="auth-field auth-field--check">
            <input asp-for="Input.RememberMe" type="checkbox" />
            <label asp-for="Input.RememberMe">Beni Hatirla</label>
        </div>
        <button class="auth-btn" type="submit">Giris Yap</button>
    </form>
    <p class="auth-switch">Hesabin yok mu? <a class="auth-link" asp-page="/Account/Register">Kayit Ol</a></p>
</div></div>
<script>
function togglePwd(id,btn){const i=document.getElementById(id);i.type=i.type==="password"?"text":"password";btn.textContent=i.type==="password"?"👁":"🙈";}
</script>
</body></html>
'@ | Set-Content -Encoding UTF8 "Pages\Account\Login.cshtml"

# ── Pages\Account\Login.cshtml.cs ─────────────────────────────────────────────
@'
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
'@ | Set-Content -Encoding UTF8 "Pages\Account\Login.cshtml.cs"

# ── Pages\Account\Register.cshtml ─────────────────────────────────────────────
@'
@page
@model lab3.Pages.Account.RegisterModel
@{ Layout = null; }
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="utf-8" />
    <title>Kayit Ol</title>
    <link rel="stylesheet" href="~/css/style_1.css" />
    <link rel="stylesheet" href="~/css/auth.css" />
</head>
<body class="auth-body">
<div class="auth-wrapper"><div class="auth-card">
    <div class="auth-logo">CENG Web Demo</div>
    <h1 class="auth-title">Kayit Ol</h1>
    <form method="post" enctype="multipart/form-data">
        @Html.AntiForgeryToken()
        <div asp-validation-summary="ModelOnly" class="auth-alert auth-alert--error"></div>
        <div class="auth-field">
            <label class="auth-label">Kullanici Adi</label>
            <input asp-for="Input.UserName" class="auth-input" placeholder="kullanici adi" />
            <span asp-validation-for="Input.UserName" class="auth-validation"></span>
        </div>
        <div class="auth-field">
            <label class="auth-label">Ad</label>
            <input asp-for="Input.FirstName" class="auth-input" placeholder="adiniz" />
        </div>
        <div class="auth-field">
            <label class="auth-label">Soyad</label>
            <input asp-for="Input.LastName" class="auth-input" placeholder="soyadiniz" />
        </div>
        <div class="auth-field">
            <label class="auth-label">E-posta</label>
            <input asp-for="Input.Email" class="auth-input" placeholder="email@ornek.com" />
            <span asp-validation-for="Input.Email" class="auth-validation"></span>
        </div>
        <div class="auth-field">
            <label class="auth-label">Sifre</label>
            <div class="auth-input-wrap">
                <input asp-for="Input.Password" class="auth-input" placeholder="en az 6 karakter" oninput="checkStrength(this.value)" />
                <button type="button" class="auth-eye" onclick="togglePwd('Input_Password',this)">👁</button>
            </div>
            <div class="auth-strength"><div class="auth-strength__bar" id="sbar"></div></div>
            <span class="auth-strength__label" id="slabel"></span>
            <span asp-validation-for="Input.Password" class="auth-validation"></span>
        </div>
        <div class="auth-field">
            <label class="auth-label">Sifre Tekrar</label>
            <div class="auth-input-wrap">
                <input asp-for="Input.ConfirmPassword" class="auth-input" placeholder="sifreyi tekrarlayin" />
                <button type="button" class="auth-eye" onclick="togglePwd('Input_ConfirmPassword',this)">👁</button>
            </div>
            <span asp-validation-for="Input.ConfirmPassword" class="auth-validation"></span>
        </div>
        <div class="auth-field">
            <label class="auth-label">Profil Fotografı</label>
            <input asp-for="Input.ProfilePhoto" type="file" class="auth-input auth-input--file" accept="image/jpeg,image/png,image/webp" />
        </div>
        <button class="auth-btn" type="submit">Kayit Ol</button>
    </form>
    <p class="auth-switch">Zaten hesabin var mi? <a class="auth-link" asp-page="/Account/Login">Giris Yap</a></p>
</div></div>
<script>
function togglePwd(id,btn){const i=document.getElementById(id);i.type=i.type==="password"?"text":"password";btn.textContent=i.type==="password"?"👁":"🙈";}
function checkStrength(v){let s=0;if(v.length>=6)s++;if(v.length>=10)s++;if(/[A-Z]/.test(v))s++;if(/[0-9]/.test(v))s++;if(/[^A-Za-z0-9]/.test(v))s++;const l=[{l:"",c:"#e0e0e0",w:"0%"},{l:"Cok Zayif",c:"#e74c3c",w:"20%"},{l:"Zayif",c:"#e67e22",w:"40%"},{l:"Orta",c:"#f1c40f",w:"60%"},{l:"Guclu",c:"#2ecc71",w:"80%"},{l:"Cok Guclu",c:"#27ae60",w:"100%"}][s]||{l:"",c:"#e0e0e0",w:"0%"};const b=document.getElementById("sbar");b.style.width=l.w;b.style.background=l.c;const lb=document.getElementById("slabel");lb.textContent=l.l;lb.style.color=l.c;}
</script>
</body></html>
'@ | Set-Content -Encoding UTF8 "Pages\Account\Register.cshtml"

# ── Pages\Account\Register.cshtml.cs ──────────────────────────────────────────
@'
using System.ComponentModel.DataAnnotations;
using lab3.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace lab3.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly UserManager<AppUser>  _um;
    private readonly SignInManager<AppUser> _sm;
    public RegisterModel(UserManager<AppUser> um, SignInManager<AppUser> sm) { _um=um; _sm=sm; }

    [BindProperty] public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required][StringLength(30,MinimumLength=3)] public string UserName { get; set; } = string.Empty;
        [Required] public string FirstName { get; set; } = string.Empty;
        [Required] public string LastName  { get; set; } = string.Empty;
        [Required][EmailAddress] public string Email { get; set; } = string.Empty;
        [Required][StringLength(100,MinimumLength=6)][DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
        [Required][DataType(DataType.Password)][Compare("Password",ErrorMessage="Sifreler eslesmiyor.")] public string ConfirmPassword { get; set; } = string.Empty;
        public IFormFile? ProfilePhoto { get; set; }
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var user = new AppUser { UserName=Input.UserName, Email=Input.Email, FirstName=Input.FirstName, LastName=Input.LastName };
        if (Input.ProfilePhoto is { Length: > 0 })
        {
            using var ms = new MemoryStream();
            await Input.ProfilePhoto.CopyToAsync(ms);
            user.ProfilePhoto = ms.ToArray();
            user.ProfilePhotoContentType = Input.ProfilePhoto.ContentType;
        }
        var result = await _um.CreateAsync(user, Input.Password);
        if (result.Succeeded) { await _sm.SignInAsync(user, false); return RedirectToPage("/Index"); }
        foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
        return Page();
    }
}
'@ | Set-Content -Encoding UTF8 "Pages\Account\Register.cshtml.cs"

# ── Pages\Account\Logout.cshtml ───────────────────────────────────────────────
@'
@page
@model lab3.Pages.Account.LogoutModel
'@ | Set-Content -Encoding UTF8 "Pages\Account\Logout.cshtml"

# ── Pages\Account\Logout.cshtml.cs ────────────────────────────────────────────
@'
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
'@ | Set-Content -Encoding UTF8 "Pages\Account\Logout.cshtml.cs"

# ── Pages\Index.cshtml.cs ─────────────────────────────────────────────────────
@'
using lab3.Data;
using lab3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace lab3.Pages;

[Authorize]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _um;
    public IndexModel(AppDbContext db, UserManager<AppUser> um) { _db=db; _um=um; }

    public string[] StudentNames  { get; set; } = Array.Empty<string>();
    public int[]    MidtermGrades { get; set; } = Array.Empty<int>();
    public int[]    FinalGrades   { get; set; } = Array.Empty<int>();
    public string[] LetterGrades  { get; set; } = Array.Empty<string>();
    public List<AppUser>    AllUsers      { get; set; } = new();
    public List<ImageModel> GalleryImages { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        StudentNames  = new[]{"Ayse","Mehmet","Zeynep"};
        MidtermGrades = new[]{70,55,90};
        FinalGrades   = new[]{80,60,75};
        LetterGrades  = new[]{"-","-","-"};
        AllUsers      = await _um.Users.ToListAsync();
        GalleryImages = await _db.Images.OrderByDescending(i=>i.UploadedAt).ToListAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostUploadImageAsync(IFormFile uploadedFile)
    {
        if (uploadedFile is not { Length: > 0 }) return RedirectToPage();
        using var ms = new MemoryStream();
        await uploadedFile.CopyToAsync(ms);
        _db.Images.Add(new ImageModel { FileName=uploadedFile.FileName, ContentType=uploadedFile.ContentType, FileSize=uploadedFile.Length, Data=ms.ToArray(), UploadedByUserId=_um.GetUserId(User), UploadedAt=DateTime.UtcNow });
        await _db.SaveChangesAsync();
        return RedirectToPage();
    }
}
'@ | Set-Content -Encoding UTF8 "Pages\Index.cshtml.cs"

# ── wwwroot\css\auth.css ──────────────────────────────────────────────────────
@'
.auth-body{min-height:100vh;display:flex;align-items:center;justify-content:center;background:#d7ecfb;font-family:"Segoe UI",sans-serif;margin:0;}
.auth-wrapper{width:100%;max-width:440px;padding:20px;margin:40px auto;}
.auth-card{background:white;border-radius:18px;padding:36px 32px;box-shadow:0 12px 32px rgba(0,0,0,.10);}
.auth-logo{text-align:center;font-weight:700;font-size:13px;color:#888;letter-spacing:1px;text-transform:uppercase;margin-bottom:6px;}
.auth-title{text-align:center;font-size:24px;font-weight:700;color:#1a1a2e;margin:0 0 20px 0;}
.auth-alert{padding:11px 14px;border-radius:10px;font-size:14px;margin-bottom:14px;}
.auth-alert--error{background:#fdecea;color:#c0392b;border-left:4px solid #e74c3c;}
.auth-alert--success{background:#eafaf1;color:#1e8449;border-left:4px solid #2ecc71;}
.auth-field{margin-bottom:14px;}
.auth-field--check{display:flex;align-items:center;gap:8px;font-size:14px;color:#555;}
.auth-label{display:block;font-size:13px;font-weight:600;color:#444;margin-bottom:5px;}
.auth-input-wrap{position:relative;display:flex;align-items:center;}
.auth-input{width:100%;padding:10px 14px;border:1.5px solid #dde3ec;border-radius:10px;font-size:14px;font-family:inherit;color:#1a1a2e;background:#f9fbfd;box-sizing:border-box;transition:border-color .2s,box-shadow .2s;outline:none;}
.auth-input:focus{border-color:#4a90d9;box-shadow:0 0 0 3px rgba(74,144,217,.15);background:#fff;}
.auth-input--file{padding:7px 10px;cursor:pointer;}
.auth-validation{font-size:12px;color:#e74c3c;margin-top:3px;display:block;}
.auth-eye{position:absolute;right:10px;background:none;border:none;cursor:pointer;font-size:15px;padding:4px;color:#888;}
.auth-strength{margin-top:5px;height:4px;background:#e8ecf0;border-radius:99px;overflow:hidden;}
.auth-strength__bar{height:100%;width:0%;border-radius:99px;transition:width .3s,background .3s;}
.auth-strength__label{font-size:12px;font-weight:600;margin-top:3px;display:block;}
.auth-btn{width:100%;padding:12px;background:#111;color:white;border:none;border-radius:10px;font-size:15px;font-weight:600;font-family:inherit;cursor:pointer;margin-top:4px;transition:transform .15s,box-shadow .15s;}
.auth-btn:hover{background:#222;transform:translateY(-1px);box-shadow:0 6px 16px rgba(0,0,0,.18);}
.auth-switch{text-align:center;font-size:14px;color:#666;margin:16px 0 0;}
.auth-link{color:#2b5fd9;font-weight:600;text-decoration:none;}
.auth-link:hover{text-decoration:underline;}
.logout-btn{background:#e74c3c;color:white;border:none;padding:6px 14px;border-radius:20px;font-size:13px;font-weight:600;cursor:pointer;font-family:"Segoe UI",sans-serif;transition:background .2s;}
.logout-btn:hover{background:#c0392b;}
'@ | Set-Content -Encoding UTF8 "wwwroot\css\auth.css"

Write-Host ""
Write-Host "✅ Tüm dosyalar oluşturuldu!" -ForegroundColor Green
Write-Host ""
Write-Host "Şimdi şu komutları çalıştır:" -ForegroundColor Yellow
Write-Host "  dotnet ef migrations add InitialIdentity"
Write-Host "  dotnet ef database update"
Write-Host "  dotnet run"
