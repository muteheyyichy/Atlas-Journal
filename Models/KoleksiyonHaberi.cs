namespace AtlasJournal.Models;

public class KoleksiyonHaberi
{
    public int Id { get; set; }

    public string Baslik { get; set; }

    public string Url { get; set; }

    public string Kaynak { get; set; }

    public string KullaniciNotu { get; set; }

    public string KoleksiyonTuru { get; set; }

    public DateTime KayitTarihi { get; set; } = DateTime.Now;
}