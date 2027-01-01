using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_School.Data;
using Project_School.Models;
using System.Security.Claims;

namespace Project_School.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<AppUser> _hasher = new();

        public AccountController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Login(string? returnUrl = null)
        {
            // First run: no account yet, so create one
            if (!await _context.Set<AppUser>().AnyAsync())
                return RedirectToAction(nameof(Setup));

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(model);

            var userName = model.UserName.Trim();
            var user = await _context.Set<AppUser>().FirstOrDefaultAsync(u => u.UserName == userName);
            if (user == null ||
                _hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Wrong username or password");
                return View(model);
            }

            await SignInAsync(user);
            return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Setup()
        {
            if (await _context.Set<AppUser>().AnyAsync()) return RedirectToAction(nameof(Login));
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Setup(LoginViewModel model)
        {
            // Only allowed while there is no account at all
            if (await _context.Set<AppUser>().AnyAsync()) return RedirectToAction(nameof(Login));
            if (!ModelState.IsValid) return View(model);

            // The first account is the Admin
            var user = new AppUser { UserName = model.UserName.Trim(), Role = "Admin" };
            user.PasswordHash = _hasher.HashPassword(user, model.Password);
            _context.Add(user);
            await _context.SaveChangesAsync();

            await SignInAsync(user);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        public IActionResult AccessDenied() =>
            Content("អ្នកគ្មានសិទ្ធិចូលទំព័រនេះទេ", "text/plain; charset=utf-8");

        private Task SignInAsync(AppUser user)
        {
            var identity = new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.Role, user.Role)
                },
                CookieAuthenticationDefaults.AuthenticationScheme);
            return HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }
    }
}