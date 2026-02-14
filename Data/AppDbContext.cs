using AstroDB.Configs;
using AstroDB.Models;
using Microsoft.EntityFrameworkCore;


namespace AstroDB.Data;

public class AppDbContext : DbContext
{
    // Ваши таблицы
    public DbSet<AstroObject> AstroObjects { get; set; }
    public DbSet<Constellation> Constellations { get; set; }
    public DbSet<ObjectType> ObjectTypes { get; set; }
    public DbSet<StarColor> StarColors { get; set; }
    public DbSet<WishlistEntry> WishlistEntries { get; set; } = null!;

    public AppDbContext()
    {
        
    }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

        if (!optionsBuilder.IsConfigured)
        {
            
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=postgres;Username=postgres");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<WishlistEntry>()
        .HasOne(w => w.AstroObject)
        .WithMany()
        .OnDelete(DeleteBehavior.Cascade);
        // Ваши конфиги (если есть)
        modelBuilder.ApplyConfiguration(new AstroDB.Configs.AstroObjectConfiguration());
        modelBuilder.ApplyConfiguration(new AstroDB.Configs.WishlistEntryConfiguration());
    }
}