using Microsoft.EntityFrameworkCore;
using AtlasJournal.Data;
using AtlasJournal.Models;
using Microsoft.AspNetCore.Authentication.Cookies;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();
// Kullanıcıların sisteme giriş yapabilmesi için çerez (cookie) tabanlı kimlik doğrulama sistemimi projeme dahil ettim.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(ayarlar =>
    {
        // Eğer giriş yapmamış biri gizli bir sayfaya girmeye çalışırsa onu otomatik olarak bu adrese yönlendirmesini söyledim.
        ayarlar.LoginPath = "/Hesap/GirisYap";
    });

// SQLite Veritabanı Bağlantımızı Sisteme Tanıtıyoruz
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();