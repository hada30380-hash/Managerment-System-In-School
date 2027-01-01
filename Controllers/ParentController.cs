using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_School.Data;
using Project_School.Models;

namespace Project_School.Controllers
{
    public class ParentController : Controller
    {
        private readonly AppDbContext _context;

        public ParentController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.Set<Parent>().AsNoTracking().OrderBy(x => x.FatherName).ToListAsync());

        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.Set<Parent>().FindAsync(id);
            return item == null ? NotFound() : View(item);
        }

        public IActionResult Create() => View(new Parent());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Parent item)
        {
            if (!ModelState.IsValid) return View(item);

            _context.Add(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.Set<Parent>().FindAsync(id);
            return item == null ? NotFound() : View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Parent item)
        {
            if (id != item.ParentId) return NotFound();
            if (!ModelState.IsValid) return View(item);

            var existing = await _context.Set<Parent>().FindAsync(id);
            if (existing == null) return NotFound();

            _context.Entry(existing).CurrentValues.SetValues(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Set<Parent>().FindAsync(id);
            return item == null ? NotFound() : View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Set<Parent>().FindAsync(id);
            if (item == null) return NotFound();

            if (await _context.Set<Student>().AnyAsync(x => x.ParentId == id))
            {
                TempData["Error"] = "Cannot delete: this record is used by student records.";
                return RedirectToAction(nameof(Index));
            }

            _context.Remove(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
