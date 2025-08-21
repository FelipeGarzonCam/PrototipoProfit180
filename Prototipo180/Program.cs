using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Prototipo180.Data;
using Prototipo180.Models;
using Prototipo180.Services;

var builder = WebApplication.CreateBuilder(args);

// 1) DB + Identity (igual que antes)
var connection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(connection));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
       .AddEntityFrameworkStores<ApplicationDbContext>()
       .AddDefaultTokenProviders();

// 2) RazorPages y sesión simple (para tu logout, nada de Google OAuth)
builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromMinutes(30);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
});

// 3) **SIN** AddGoogle, **SIN** OpenIdConnect
builder.Services.AddAuthentication()
                .AddCookie();          // sólo cookies locales

// 4) DI del servicio de calendario (usa Service Account)
builder.Services.AddScoped<ICalendarService, CalendarService>();
builder.Services.AddRazorPages();
// registro de tu servicio de Google Calendar
builder.Services.AddSingleton<CalendarServiceProxy>();

// Agregar HttpClientFactory para WhatsApp
builder.Services.AddHttpClient();

var app = builder.Build();

app.UseSession();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
