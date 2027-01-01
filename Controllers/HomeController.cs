using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_School.Data;
using Project_School.Models;
using System.Diagnostics;

namespace Project_School.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            ViewBag.Students = await _context.Set<Student>().CountAsync();
            ViewBag.Teachers = await _context.Set<Teacher>().CountAsync();
            ViewBag.Parents = await _context.Set<Parent>().CountAsync();
            ViewBag.Departments = await _context.Set<Department>().CountAsync();
            return View();
        }

        public IActionResult Error() => Content("Something went wrong.");
    }
}
