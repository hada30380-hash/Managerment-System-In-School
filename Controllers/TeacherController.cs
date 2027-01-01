using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project_School.Data;
using Project_School.Models;
using Project_School.Services;

namespace Project_School.Controllers
{
    public class TeacherController : Controller
    {
        private const string ImageFolder = "teachers";
        private readonly AppDbContext _context;
        private readonly ImageService _imageService;

        public TeacherController(AppDbContext context, ImageService imageService)
        {
            _context = context;
            _imageService = imageService;
        }

        public async Task<IActionResult> Index()
        {
            var teachers = await _context.Set<Teacher>()
                .AsNoTracking()
                .Include(s => s.Departments)
                .Include(s => s.TeacherTypes)
                .OrderBy(s => s.FirstName)
                .ToListAsync();
            return View(teachers);
        }

        public async Task<IActionResult> Details(int id)
        {
            var teacher = await FindWithDetailsAsync(id);
            return teacher == null ? NotFound() : View(teacher);
        }

        public async Task<IActionResult> Create()
        {
            await LoadListsAsync();
            return View(new Teacher { DateOfBirth = DateOnly.FromDateTime(DateTime.Today.AddYears(-25)) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    teacher.TeacherUrl = await _imageService.SaveImageAsync(teacher.TeacherImage, ImageFolder);
                    _context.Set<Teacher>().Add(teacher);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(nameof(Teacher.TeacherImage), ex.Message);
                }
            }

            await LoadListsAsync(teacher);
            return View(teacher);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var teacher = await _context.Set<Teacher>().FindAsync(id);
            if (teacher == null) return NotFound();

            await LoadListsAsync(teacher);
            return View(teacher);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Teacher teacher)
        {
            if (id != teacher.TeacherId) return NotFound();

            var existing = await _context.Set<Teacher>().FindAsync(id);
            if (existing == null) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var oldImage = existing.TeacherUrl;
                    var newImage = await _imageService.SaveImageAsync(teacher.TeacherImage, ImageFolder);

                    // Keep the stored image path unless a new image was uploaded
                    teacher.TeacherUrl = newImage ?? oldImage;
                    _context.Entry(existing).CurrentValues.SetValues(teacher);
                    await _context.SaveChangesAsync();

                    if (newImage != null)
                        _imageService.DeleteImage(oldImage);

                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(nameof(Teacher.TeacherImage), ex.Message);
                }
            }

            teacher.TeacherUrl = existing.TeacherUrl;
            await LoadListsAsync(teacher);
            return View(teacher);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var teacher = await FindWithDetailsAsync(id);
            return teacher == null ? NotFound() : View(teacher);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var teacher = await _context.Set<Teacher>().FindAsync(id);
            if (teacher == null) return NotFound();

            _context.Set<Teacher>().Remove(teacher);
            await _context.SaveChangesAsync();
            _imageService.DeleteImage(teacher.TeacherUrl);

            return RedirectToAction(nameof(Index));
        }

        private Task<Teacher?> FindWithDetailsAsync(int id) =>
            _context.Set<Teacher>()
                .AsNoTracking()
                .Include(t => t.Departments)
                .Include(t => t.TeacherTypes)
                .FirstOrDefaultAsync(t => t.TeacherId == id);

        private async Task LoadListsAsync(Teacher? teacher = null)
        {
            var departments = await _context.Set<Department>().AsNoTracking().OrderBy(d => d.DepartmentName).ToListAsync();
            var types = await _context.Set<TeacherType>().AsNoTracking().OrderBy(x => x.TeacherTypeName).ToListAsync();
            ViewBag.Departments = new SelectList(departments, "DepartmentId", "DepartmentName", teacher?.DepartmentId);
            ViewBag.TeacherTypes = new SelectList(types, "TeacherTypeId", "TeacherTypeName", teacher?.TeacherTypeId);
        }
    }
}
