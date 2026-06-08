using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AtlasJournal.Models;
using System.Net.Http;
using System.Threading.Tasks;
using AtlasJournal.Data; // ApplicationDbContext'i tanıyabilmesi için projemin Data klasörünü buraya bağladım.

namespace AtlasJournal.Controllers;

public class HomeController : Controller
{
    
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public IActionResult Index()
    {
        return View();
    }
    
    public IActionResult Ulkeler()
    {
        return View();
    }
    
    public IActionResult Baskentler()
    {
        return View();
    }
    
    public IActionResult DunyaBasini()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpGet]
    public async Task<IActionResult> GercekHaberleriGetir(string ulkeAdi)
    {
        string apiKey = "1cba70910f9142e5b02e7039f1374b58"; 
        
        string guvenliArama = Uri.EscapeDataString(ulkeAdi);

        string url = $"https://newsapi.org/v2/everything?qInTitle={guvenliArama}&domains=bbc.co.uk,bbc.com,aljazeera.com,trtworld.com,trthaber.com,dw.com,voanews.com,amerikaninsesi.com,reuters.com,cnn.com,sputnikglobe.com,sputniknews.com.tr,yenisafak.com,gzt.com,ahaber.com.tr,haberturk.com&sortBy=publishedAt&apiKey={apiKey}";

        using (HttpClient client = new HttpClient())
        {
            client.DefaultRequestHeaders.Add("User-Agent", "AtlasJournalApp/1.0");

            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();

                return Content(responseBody, "application/json");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }

    [HttpPost]
    public async Task<IActionResult> HaberiKaydet([FromBody] KoleksiyonHaberi yeniKayit)
    {
        try
        {
            _context.KoleksiyonHaberleri.Add(yeniKayit);
            
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Harika! Haber ve notum başarıyla koleksiyona eklendi." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
    [HttpGet]
    public IActionResult Notlar()
    {
        var kaydedilenHaberler = _context.KoleksiyonHaberleri
            .OrderByDescending(k => k.KayitTarihi)
            .ToList();

        return View(kaydedilenHaberler);
    }
}