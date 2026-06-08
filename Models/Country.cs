namespace AtlasJournal.Models;

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; 
    public string? CapitalCity { get; set; }         
    public string? MapCode { get; set; }             
    
    
    public List<SavedArticle> SavedArticles { get; set; } = new List<SavedArticle>(); // Bire çok ilişki için tuttuk, bir ülkenin çok fazla haberi olabilir
}