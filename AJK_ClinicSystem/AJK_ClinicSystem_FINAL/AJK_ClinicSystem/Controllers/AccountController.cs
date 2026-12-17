using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AJK_ClinicSystem.Data;
using AJK_ClinicSystem.Models;
using AJK_ClinicSystem.ViewModels;

namespace AJK_ClinicSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ClinicDbContext _context;
        private readonly IPasswordHasher<UserAccount> _hasher;

        public AccountController(ClinicDbContext context, IPasswordHasher<UserAccount> hasher)
        {
            _context = context;
            _hasher = hasher;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole(Roles.Admin))
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                return RedirectToAction("Index", "Appointments");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Include the Role lookup table so we have Role.RoleName
            UserAccount? account = _context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Email == model.Email);

            bool passwordIsCorrect = account != null &&
                _hasher.VerifyHashedPassword(account, account.PasswordHash, model.Password) != PasswordVerificationResult.Failed;

            if (account == null || !passwordIsCorrect)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            string roleName = account.Role?.RoleName ?? string.Empty;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, account.UserId.ToString()),
                new Claim(ClaimTypes.Name, GetDisplayName(account)),
                new Claim(ClaimTypes.Email, account.Email),
                new Claim(ClaimTypes.Role, roleName)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = model.RememberMe });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            if (account.RoleId == Roles.AdminId)
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            return RedirectToAction("Index", "Appointments");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private string GetDisplayName(UserAccount account)
        {
            string? name = null;

            if (account.RoleId == Roles.PatientId)
            {
                name = _context.Patients.Where(p => p.UserId == account.UserId).Select(p => p.FullName).FirstOrDefault();
            }
            else if (account.RoleId == Roles.DoctorId)
            {
                name = _context.Doctors.Where(d => d.UserId == account.UserId).Select(d => d.FullName).FirstOrDefault();
            }
            else if (account.RoleId == Roles.StaffId)
            {
                name = _context.StaffMembers.Where(s => s.UserId == account.UserId).Select(s => s.FullName).FirstOrDefault();
            }

            return name ?? account.Email;
        }
    }
}
