namespace AtlasJournal.Models;

public class SavedArticle
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? SourceUrl { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime PublishedDate { get; set; }

    
    public int CountryId { get; set; }
    public Country? Country { get; set; }

    
    public int FolderId { get; set; }
    public Folder? Folder { get; set; }

    
    public List<ArticleNote> ArticleNotes { get; set; } = new List<ArticleNote>();
}