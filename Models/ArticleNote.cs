namespace AtlasJournal.Models;

public class ArticleNote
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int SavedArticleId { get; set; }
    public SavedArticle? SavedArticle { get; set; }
}