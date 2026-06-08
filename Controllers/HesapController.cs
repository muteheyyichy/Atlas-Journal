using Microsoft.AspNetCore.Mvc;
using AtlasJournal.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using AtlasJournal.Data; // ApplicationDbContext nerede duruyorsa (Models veya Data), oranın using'i olmalı.

namespace AtlasJournal.Controllers;

public class HesapController : Controller
{
    private readonly ApplicationDbContext _context;

    public HesapController(ApplicationDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public IActionResult KayitOl()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> KayitOl(Kullanici yeniKullanici)
    {
        var varMi = _context.Kullanicilar.Any(k => k.Email == yeniKullanici.Email);
        
        if (varMi)
        {
            ViewBag.Hata = "Bu e-posta adresi zaten kullanılıyor!";
            return View();
        }

        _context.Kullanicilar.Add(yeniKullanici);
        await _context.SaveChangesAsync();
        return RedirectToAction("GirisYap");
    }



    [HttpGet]
    public IActionResult GirisYap()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> GirisYap(string email, string sifre)
    {
        var kullanici = _context.Kullanicilar.FirstOrDefault(k => k.Email == email && k.Sifre == sifre);

        if (kullanici != null)
        {
            var talepler = new List<Claim>
            {
                new Claim(ClaimTypes.Name, kullanici.AdSoyad),
                new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString())
            };

            var kimlik = new ClaimsIdentity(talepler, CookieAuthenticationDefaults.AuthenticationScheme);
            var anahtar = new ClaimsPrincipal(kimlik);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, anahtar);

            return RedirectToAction("Index", "Home");
        }

        ViewBag.Hata = "E-posta veya şifre hatalı!";
        return View();
    }



    public async Task<IActionResult> CikisYap()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("GirisYap");
    }
}