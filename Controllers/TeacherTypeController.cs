using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_School.Data;
using Project_School.Models;

namespace Project_School.Controllers
{
    public class TeacherTypeController : Controller
    {
        private readonly AppDbContext _context;

        public TeacherTypeController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.Set<TeacherType>().AsNoTracking().OrderBy(x => x.TeacherTypeName).ToListAsync());

        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.Set<TeacherType>().FindAsync(id);
            return item == null ? NotFound() : View(item);
        }

        public IActionResult Create() => View(new TeacherType());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TeacherType item)
        {
            if (!ModelState.IsValid) return View(item);

            _context.Add(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.Set<TeacherType>().FindAsync(id);
            return item == null ? NotFound() : View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TeacherType item)
        {
            if (id != item.TeacherTypeId) return NotFound();
            if (!ModelState.IsValid) return View(item);

            var existing = await _context.Set<TeacherType>().FindAsync(id);
            if (existing == null) return NotFound();

            _context.Entry(existing).CurrentValues.SetValues(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Set<TeacherType>().FindAsync(id);
            return item == null ? NotFound() : View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Set<TeacherType>().FindAsync(id);
            if (item == null) return NotFound();

            if (await _context.Set<Teacher>().AnyAsync(x => x.TeacherTypeId == id))
            {
                TempData["Error"] = "Cannot delete: this record is used by teacher records.";
                return RedirectToAction(nameof(Index));
            }

            _context.Remove(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
