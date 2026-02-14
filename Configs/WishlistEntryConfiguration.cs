using AstroDB.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AstroDB.Configs;

public class WishlistEntryConfiguration : IEntityTypeConfiguration<WishlistEntry>
{
    public void Configure(EntityTypeBuilder<WishlistEntry> builder)
    {
        
        builder.ToTable("wishlist_entries");

        //  Primary Key
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");

        //  Колонки
        builder.Property(x => x.AddedDate)
            .HasColumnName("added_date")
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasColumnName("notes");

        builder.Property(x => x.IsObserved)
            .HasColumnName("is_observed")
            .IsRequired();

        // 4. Внешний ключ (самое важное место!)
        builder.Property(x => x.AstroObjectId)
            .HasColumnName("astro_object_id") 
            .IsRequired();

        // Настройка связи
        builder.HasOne(x => x.AstroObject)
            .WithMany()
            .HasForeignKey(x => x.AstroObjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}