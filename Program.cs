using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Project_School.Data;
using Project_School.Models;
using Project_School.Repositories.ImageRepository;
using Project_School.Repositories.Interfaces;
using Project_School.Services;

var builder = WebApplication.CreateBuilder(args);

var connection = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connection))
{
    connection = @"Server=DESKTOP-H51EPCH\SQLEXPRESS;Database=Project-School;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";
}

// Every controller requires login, except those marked [AllowAnonymous]
builder.Services.AddControllersWithViews(options => options.Filters.Add(new AuthorizeFilter()));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => options.LoginPath = "/Account/Login");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connection));
builder.Services.AddScoped<IImageRepository, ImageRepository>();
builder.Services.AddScoped<ImageService>();

var app = builder.Build();

// បណ្ដោះអាសន្ន៖ បង្កើត ឬ reset account Admin
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var user = await db.Set<AppUser>().FirstOrDefaultAsync(u => u.UserName == "Admin");

    if (user == null)
    {
        user = new AppUser();
        db.Add(user);
    }

    user.UserName = "Admin";
    user.PasswordHash = new PasswordHasher<AppUser>().HashPassword(user, "12345678");
    await db.SaveChangesAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();