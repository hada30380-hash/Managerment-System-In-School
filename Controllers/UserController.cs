using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Project_School.Data;
using Project_School.Models;
using Project_School.Services;

namespace Project_School.Controllers
{
    public class UserController : Controller
    {
        private const string ImageFolder = "users";
        private readonly AppDbContext _context;
        private readonly ImageService _imageService;
        private readonly PasswordHasher<AppUser> _hasher = new();

        public UserController(AppDbContext context, ImageService imageService)
        {
            _context = context;
            _imageService = imageService;
        }

        // Only admins (and the first account) may manage users
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var name = User.Identity?.Name;
            var me = await _context.Set<AppUser>().AsNoTracking().FirstOrDefaultAsync(u => u.UserName == name);
            if (me == null || (me.Role != "Admin" && me.AppUserId != await FirstIdAsync()))
            {
                context.Result = new ContentResult { StatusCode = 403, Content = "Only an admin can manage users." };
                return;
            }
            await next();
        }

        public async Task<IActionResult> Index() =>
            View(await _context.Set<AppUser>().AsNoTracking().OrderBy(u => u.UserName).ToListAsync());

        public async Task<IActionResult> Details(int id)
        {
            var user = await _context.Set<AppUser>().FindAsync(id);
            return user == null ? NotFound() : View(user);
        }

        public IActionResult Create() => View(new UserFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserFormViewModel model)
        {
            var name = model.UserName?.Trim() ?? "";
            if (string.IsNullOrEmpty(model.Password))
                ModelState.AddModelError(nameof(model.Password), "Password is required");
            if (await _context.Set<AppUser>().AnyAsync(u => u.UserName == name))
                ModelState.AddModelError(nameof(model.UserName), "Username already exists");
            if (!ModelState.IsValid) return View(model);

            var user = new AppUser { UserName = name, Role = model.Role };
            user.PasswordHash = _hasher.HashPassword(user, model.Password!);
            try
            {
                user.Image = await _imageService.SaveImageAsync(model.ImageFile, ImageFolder);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
                return View(model);
            }

            _context.Add(user);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var user = await _context.Set<AppUser>().FindAsync(id);
            if (user == null) return NotFound();

            return View(new UserFormViewModel
            {
                AppUserId = user.AppUserId,
                UserName = user.UserName,
                Role = user.Role,
                Image = user.Image
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserFormViewModel model)
        {
            if (id != model.AppUserId) return NotFound();
            var user = await _context.Set<AppUser>().FindAsync(id);
            if (user == null) return NotFound();

            // The username is not changed here, because the login cookie uses it
            ModelState.Remove(nameof(model.UserName));
            model.UserName = user.UserName;
            model.Image = user.Image;

            if (id == await FirstIdAsync()) model.Role = "Admin";
            if (!ModelState.IsValid) return View(model);

            var oldImage = user.Image;
            string? newImage;
            try
            {
                newImage = await _imageService.SaveImageAsync(model.ImageFile, ImageFolder);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
                return View(model);
            }

            user.Role = model.Role;
            user.Image = newImage ?? oldImage;
            if (!string.IsNullOrEmpty(model.Password))
                user.PasswordHash = _hasher.HashPassword(user, model.Password);
            await _context.SaveChangesAsync();

            if (newImage != null) _imageService.DeleteImage(oldImage);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Set<AppUser>().FindAsync(id);
            return user == null ? NotFound() : View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Set<AppUser>().FindAsync(id);
            if (user == null) return NotFound();

            if (user.UserName == User.Identity?.Name || id == await FirstIdAsync())
            {
                TempData["Error"] = "You cannot delete your own account or the first admin.";
                return RedirectToAction(nameof(Index));
            }

            _context.Set<AppUser>().Remove(user);
            await _context.SaveChangesAsync();
            _imageService.DeleteImage(user.Image);
            return RedirectToAction(nameof(Index));
        }

        private async Task<int> FirstIdAsync() =>
            (await _context.Set<AppUser>().AsNoTracking().OrderBy(u => u.AppUserId).FirstOrDefaultAsync(u => true))?.AppUserId ?? 0;
    }
}
