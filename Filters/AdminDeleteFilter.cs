using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Project_School.Data;
using Project_School.Models;

namespace Project_School.Filters
{
    // Only an admin can delete. Other users can view, add and edit.
    public class AdminDeleteFilter : IAsyncActionFilter
    {
        private readonly AppDbContext _context;

        public AdminDeleteFilter(AppDbContext context) => _context = context;

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Covers both the confirm page (GET) and the delete itself (POST)
            var isDelete = context.ActionDescriptor is ControllerActionDescriptor action &&
                           action.ActionName == "Delete";

            if (isDelete && !await IsAdminAsync(_context, context.HttpContext.User.Identity?.Name))
            {
                context.Result = new ContentResult { StatusCode = 403, Content = "Only an admin can delete records." };
                return;
            }

            await next();
        }

        public static async Task<bool> IsAdminAsync(AppDbContext context, string? userName)
        {
            var me = await context.Set<AppUser>().AsNoTracking().FirstOrDefaultAsync(u => u.UserName == userName);
            if (me == null) return false;
            if (me.Role == "Admin") return true;

            // The first account is always an admin
            var first = await context.Set<AppUser>().AsNoTracking().OrderBy(u => u.AppUserId).FirstOrDefaultAsync(u => true);
            return first?.AppUserId == me.AppUserId;
        }
    }
}
