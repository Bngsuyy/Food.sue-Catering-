using System.Security.Claims;
using System.Security.Cryptography;
using Catering.Web.Data;
using Catering.Web.Models;
using Catering.Web.Services;
using Catering.Web.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace Catering.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly LogService _logService;
        private readonly EmailService _emailService;

        public AuthController(
            AppDbContext context,
            LogService logService,
            EmailService emailService)
        {
            _context = context;
            _logService = logService;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            model.Email = model.Email?.Trim().ToLower() ?? "";
            model.FullName = model.FullName?.Trim() ?? "";
            // Force User role for public registration
            model.Role = "User";

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_context.Users.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError("", "This email is already registered.");
                return View(model);
            }

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                FullName = model.FullName,
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = model.Role,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            _logService.AddLog(user.Id, "Register", $"New User registered: {user.Email}");

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult RegisterCaterer()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RegisterCaterer(RegisterViewModel model)
        {
            model.Email = model.Email?.Trim().ToLower() ?? "";
            model.FullName = model.FullName?.Trim() ?? "";
            model.Role = "Caterer";

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.BusinessName))
            {
                ModelState.AddModelError("", "Business name is required for caterer registration.");
                return View(model);
            }

            if (_context.Users.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError("", "This email is already registered.");
                return View(model);
            }

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                FullName = model.FullName,
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = model.Role,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            var catererProfile = new CatererProfile
            {
                UserId = user.Id,
                BusinessName = model.BusinessName!.Trim(),
                Address = model.Address,
                Phone = model.PhoneNumber,
                IsApproved = false,
                CreatedAt = DateTime.Now
            };

            _context.CatererProfiles.Add(catererProfile);
            _context.SaveChanges();

            _logService.AddLog(user.Id, "Register", $"New Caterer registered: {user.Email}");

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            model.Email = model.Email?.Trim().ToLower() ?? "";

            if (!ModelState.IsValid)
            {
                _logService.AddLog(null, "Login Failed", "Invalid login form submitted.", "Warning");
                return View(model);
            }

            var user = _context.Users.FirstOrDefault(u => u.Email == model.Email);

            if (user == null)
            {
                _logService.AddLog(null, "Login Failed", $"User not found: {model.Email}", "Warning");
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            if (!user.IsActive)
            {
                _logService.AddLog(user.Id, "Login Failed", $"Inactive account tried to login: {user.Email}", "Warning");
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            if (user.LockedUntil.HasValue && DateTime.Now < user.LockedUntil.Value)
            {
                var remaining = (int)(user.LockedUntil.Value - DateTime.Now).TotalMinutes + 1;

                _logService.AddLog(user.Id, "Login Blocked", $"Locked account login attempt: {user.Email}", "Warning");
                ModelState.AddModelError("", $"Account is temporarily locked. Try again in {remaining} minute(s).");
                return View(model);
            }

            if (!BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                user.FailedLoginCount++;

                if (user.FailedLoginCount >= 5)
                {
                    user.LockedUntil = DateTime.Now.AddMinutes(15);
                    _context.SaveChanges();

                    _logService.AddLog(user.Id, "Account Locked", $"Account locked after 5 failed attempts: {user.Email}", "Warning");
                    ModelState.AddModelError("", "Invalid email or password.");
                    return View(model);
                }

                _context.SaveChanges();

                _logService.AddLog(user.Id, "Login Failed", $"Wrong password for {user.Email} (attempt {user.FailedLoginCount}/5)", "Warning");
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            user.FailedLoginCount = 0;
            user.LockedUntil = null;

            if (user.Role != "Admin" && user.Role != "Caterer" && user.Role != "User")
            {
                _context.SaveChanges();

                _logService.AddLog(user.Id, "Login Failed", $"Invalid role for {user.Email}: {user.Role}", "Error");
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            var otp = GenerateOtp();

            user.OtpCode = otp;
            user.OtpExpiresAt = DateTime.Now.AddMinutes(5);

            _context.SaveChanges();

            try
            {
                string subject = "Food.sue — Verification Code";
                string body = $"<p>Your one-time verification code is:</p><h2>{otp}</h2><p>This code expires in 5 minutes.</p>";

                _emailService.SendEmail(
                    user.Email,
                    subject,
                    body
                );

                _context.EmailLogs.Add(new EmailLog
                {
                    UserId = user.Id,
                    RecipientEmail = user.Email,
                    Subject = subject,
                    Body = body.Replace(otp, "[REDACTED]"),
                    Status = "Sent",
                    CreatedAt = DateTime.Now
                });
                _context.SaveChanges();

                _logService.AddLog(user.Id, "OTP Sent", $"2FA OTP sent to {user.Email}.");

                TempData["DemoCode"] = otp;
            }
            catch (Exception ex)
            {
                user.OtpCode = null;
                user.OtpExpiresAt = null;
                _context.SaveChanges();

                _logService.AddLog(user.Id, "OTP Send Failed", $"Could not send OTP to {user.Email}: {ex.Message}", "Error");

                ModelState.AddModelError("", "Verification email could not be sent. Please check email settings.");
                return View(model);
            }

            TempData["PendingUserId"] = user.Id;

            return RedirectToAction("VerifyOtp");
        }

        [HttpGet]
        public IActionResult VerifyOtp()
        {
            if (TempData["PendingUserId"] == null)
            {
                return RedirectToAction("Login");
            }

            TempData.Keep("PendingUserId");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOtp(string otpCode)
        {
            int? userId = GetPendingUserId();

            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var user = _context.Users.FirstOrDefault(u => u.Id == userId.Value);

            if (user == null)
            {
                return RedirectToAction("Login");
            }

            if (string.IsNullOrWhiteSpace(otpCode))
            {
                TempData["PendingUserId"] = user.Id;
                TempData["OtpError"] = "Verification code is required.";
                return RedirectToAction("VerifyOtp");
            }

            if (user.OtpExpiresAt == null || DateTime.Now > user.OtpExpiresAt.Value)
            {
                user.OtpCode = null;
                user.OtpExpiresAt = null;
                _context.SaveChanges();

                _logService.AddLog(user.Id, "OTP Failed", $"Expired OTP attempt for {user.Email}.", "Warning");

                TempData["OtpError"] = "Your code has expired. Please log in again.";
                return RedirectToAction("Login");
            }

            if (user.OtpCode != otpCode.Trim())
            {
                _logService.AddLog(user.Id, "OTP Failed", $"Wrong OTP for {user.Email}.", "Warning");

                TempData["PendingUserId"] = user.Id;
                TempData["OtpError"] = "Invalid code. Please try again.";
                return RedirectToAction("VerifyOtp");
            }

            user.OtpCode = null;
            user.OtpExpiresAt = null;
            _context.SaveChanges();

            await SignInUserAsync(user);

            _logService.AddLog(user.Id, "Login", $"{user.Email} logged in successfully via 2FA.");

            return RedirectByRole(user.Role);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResendOtp()
        {
            int? userId = GetPendingUserId();

            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var user = _context.Users.FirstOrDefault(u => u.Id == userId.Value);

            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var otp = GenerateOtp();

            user.OtpCode = otp;
            user.OtpExpiresAt = DateTime.Now.AddMinutes(5);

            _context.SaveChanges();

            try
            {
                string subject = "Food.sue — New Verification Code";
                string body = $"<p>Your new one-time verification code is:</p><h2>{otp}</h2><p>This code expires in 5 minutes.</p>";

                _emailService.SendEmail(
                    user.Email,
                    subject,
                    body
                );

                _context.EmailLogs.Add(new EmailLog
                {
                    UserId = user.Id,
                    RecipientEmail = user.Email,
                    Subject = subject,
                    Body = body.Replace(otp, "[REDACTED]"),
                    Status = "Sent",
                    CreatedAt = DateTime.Now
                });
                _context.SaveChanges();

                _logService.AddLog(user.Id, "OTP Resent", $"2FA OTP resent to {user.Email}.");

                TempData["OtpInfo"] = "A new code has been sent to your email.";
                TempData["DemoCode"] = otp;
            }
            catch (Exception ex)
            {
                _logService.AddLog(user.Id, "OTP Resend Failed", $"Could not resend OTP: {ex.Message}", "Error");

                TempData["OtpError"] = "Verification email could not be sent.";
            }

            TempData["PendingUserId"] = user.Id;

            return RedirectToAction("VerifyOtp");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            int? userId = null;

            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(idClaim, out int parsedId))
            {
                userId = parsedId;
            }

            _logService.AddLog(userId, "Logout", "User logged out.");

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private int? GetPendingUserId()
        {
            if (TempData["PendingUserId"] == null)
            {
                return null;
            }

            var rawValue = TempData["PendingUserId"]?.ToString();

            if (!int.TryParse(rawValue, out int userId))
            {
                return null;
            }

            TempData.Keep("PendingUserId");

            return userId;
        }

        private async Task SignInUserAsync(ApplicationUser user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity)
            );
        }

        private IActionResult RedirectByRole(string role)
        {
            if (role == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            if (role == "Caterer")
            {
                return RedirectToAction("Index", "Caterer");
            }

            return RedirectToAction("UserDashboard", "Home");
        }

        private static string GenerateOtp()
        {
            return RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        }
    }
}