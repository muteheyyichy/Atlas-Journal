namespace AtlasJournal.Models;

public class Folder
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Örn: Avrupa Ekonomisi
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<SavedArticle> SavedArticles { get; set; } = new List<SavedArticle>();
}