using EcoTracker.Models;
using EcoTracker.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
if (!Directory.Exists(webRootPath))
{
    Directory.CreateDirectory(webRootPath);
}
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IPointService, PointService>();
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages().AddRazorRuntimeCompilation();

builder.Services.AddDbContext<EcohabitsContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("Ecohabits"), 
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("Ecohabits"))
    ));
// Add session for user management
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});
builder.Services.AddLogging();

// Add authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireClaim("Role", "3"));
    options.AddPolicy("PartnerOnly", policy => policy.RequireClaim("Role", "2"));
    options.AddPolicy("CivilianOnly", policy => policy.RequireClaim("Role", "1"));
});
var uploadsPath = Path.Combine(webRootPath, "uploads");
if (!Directory.Exists(uploadsPath))
{
    Directory.CreateDirectory(uploadsPath);
    Directory.CreateDirectory(Path.Combine(uploadsPath, "proofs"));
    Directory.CreateDirectory(Path.Combine(uploadsPath, "receipts"));
}
Console.WriteLine($"WebRootPath: {webRootPath}");
Console.WriteLine($"UploadsPath: {uploadsPath}");
Console.WriteLine($"Proofs Path: {Path.Combine(uploadsPath, "proofs")}");
Console.WriteLine($"Receipts Path: {Path.Combine(uploadsPath, "receipts")}");
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();