using Microsoft.EntityFrameworkCore;
using AtlasJournal.Models;

namespace AtlasJournal.Data;

public class ApplicationDbContext : DbContext
{
    
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    
    public DbSet<Country> Countries { get; set; }
    public DbSet<Folder> Folders { get; set; }
    public DbSet<SavedArticle> SavedArticles { get; set; }
    public DbSet<ArticleNote> ArticleNotes { get; set; }
    public DbSet<KoleksiyonHaberi> KoleksiyonHaberleri { get; set; }
    
    

    public DbSet<Kullanici> Kullanicilar { get; set; }
}