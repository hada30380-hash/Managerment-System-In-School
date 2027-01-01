using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_School.Data;
using Project_School.Models;

namespace Project_School.Controllers
{
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProfileController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(IFormFile? photo)
        {
            var ext = Path.GetExtension(photo?.FileName ?? "").ToLowerInvariant();
            if (photo == null || photo.Length > 2 * 1024 * 1024 ||
                !new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(ext))
            {
                ModelState.AddModelError("", "សូមជ្រើសរូប jpg, png ឬ webp តូចជាង 2MB");
                return View();
            }

            var user = await _context.Set<AppUser>()
                .FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);
            if (user == null) return NotFound();

            var folder = Path.Combine(_env.WebRootPath, "images", "users");
            Directory.CreateDirectory(folder);
            var fileName = Guid.NewGuid() + ext;
            await using (var stream = System.IO.File.Create(Path.Combine(folder, fileName)))
                await photo.CopyToAsync(stream);

            user.Image = fileName;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
