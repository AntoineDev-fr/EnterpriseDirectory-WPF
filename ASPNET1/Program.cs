using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ASPNET1.Data;
using ASPNET1.Areas.Identity.Data;
using ASPNET1.Services;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity avec TON modèle User
builder.Services.AddDefaultIdentity<User>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

// MVC
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Services custom
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ILoginRedirectService, LoginRedirectService>();
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Home/Error");

app.UseStaticFiles();
app.UseRouting();

// Auth
app.UseAuthentication();
app.UseAuthorization();

// Routes MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Pages Identity
app.MapRazorPages(); // ne pas mettre RequireAuthorization ici !

app.Run();
