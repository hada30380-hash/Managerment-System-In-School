using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project_School.Data;
using Project_School.Models;
using Project_School.Services;

namespace Project_School.Controllers
{
    public class StudentController : Controller
    {
        private const string ImageFolder = "students";
        private readonly AppDbContext _context;
        private readonly ImageService _imageService;

        public StudentController(AppDbContext context, ImageService imageService)
        {
            _context = context;
            _imageService = imageService;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .AsNoTracking()
                .Include(s => s.Parent)
                .OrderBy(s => s.StudentCode)
                .ToListAsync();
            return View(students);
        }

        public async Task<IActionResult> Details(int id)
        {
            var student = await FindWithParentAsync(id);
            return student == null ? NotFound() : View(student);
        }

        public async Task<IActionResult> Create()
        {
            await LoadParentsAsync();
            return View(new Student { DateOfBirth = DateTime.Today.AddYears(-6) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            ModelState.Remove(nameof(Student.Parent));

            if (ModelState.IsValid)
            {
                try
                {
                    student.StudentUrl = await _imageService.SaveImageAsync(student.StudentImage, ImageFolder);
                    _context.Students.Add(student);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(nameof(Student.StudentImage), ex.Message);
                }
            }

            await LoadParentsAsync(student.ParentId);
            return View(student);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            await LoadParentsAsync(student.ParentId);
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.StudentId) return NotFound();

            var existing = await _context.Students.FindAsync(id);
            if (existing == null) return NotFound();

            ModelState.Remove(nameof(Student.Parent));

            if (ModelState.IsValid)
            {
                try
                {
                    var oldImage = existing.StudentUrl;
                    var newImage = await _imageService.SaveImageAsync(student.StudentImage, ImageFolder);

                    // Keep the stored image path unless a new image was uploaded
                    student.StudentUrl = newImage ?? oldImage;
                    _context.Entry(existing).CurrentValues.SetValues(student);
                    await _context.SaveChangesAsync();

                    if (newImage != null)
                        _imageService.DeleteImage(oldImage);

                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(nameof(Student.StudentImage), ex.Message);
                }
            }

            student.StudentUrl = existing.StudentUrl;
            await LoadParentsAsync(student.ParentId);
            return View(student);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var student = await FindWithParentAsync(id);
            return student == null ? NotFound() : View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            _imageService.DeleteImage(student.StudentUrl);

            return RedirectToAction(nameof(Index));
        }

        private Task<Student?> FindWithParentAsync(int id) =>
            _context.Students
                .AsNoTracking()
                .Include(s => s.Parent)
                .FirstOrDefaultAsync(s => s.StudentId == id);

        private async Task LoadParentsAsync(int? selectedId = null)
        {
            var parents = await _context.Set<Parent>()
                .AsNoTracking()
                .OrderBy(p => p.FatherName)
                .ToListAsync();
            ViewBag.Parents = new SelectList(parents, nameof(Parent.ParentId), nameof(Parent.FatherName), selectedId);
        }
    }
}
