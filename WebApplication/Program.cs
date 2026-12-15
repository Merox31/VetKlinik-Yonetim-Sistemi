using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication.Data;
using WebApplication.Models;
using WebApplication.Services;
using WebApplication.McpTools;

var builder = Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder(args);

// 1. Veritabanı Bağlantısı
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Identity & Şifre Kuralları ("sau" şifresini kabul etmesi için esnetildi)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 3;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor(); // MCP araçlarının oturum açmış kullanıcıyı okuması için

builder.Services.AddScoped<IClinicService, ClinicService>();

// MCP (Model Context Protocol) Sunucu Kaydı
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<VetClinicMcpTools>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllers(); // REST API (ClinicApiController) rotalarını aktif eder
app.MapMcp("/mcp").RequireAuthorization(); // Yapay Zeka MCP uç noktası yetkilendirme ile korundu

// Veritabanını ve Başlangıç Verilerini (Admin, Roller vb.) Oluştur
await DbInitializer.SeedAsync(app.Services);

app.Run();