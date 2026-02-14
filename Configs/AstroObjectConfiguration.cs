using AstroDB.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AstroDB.Configs;

public class AstroObjectConfiguration : IEntityTypeConfiguration<AstroObject>
{
    public void Configure(EntityTypeBuilder<AstroObject> builder)
    {

        builder.ToTable("astro_objects"); 
        
        builder.HasKey(x => x.Id);
        
        
        // ID
        builder.Property(x => x.Id)
            .HasColumnName("id") // как называется колонка в БД
            .IsRequired();       

        // name
        builder.Property(x => x.Name).IsRequired()
            .HasColumnName("name")      
            .HasMaxLength(200)          
            .IsRequired();

        // brightness (double)
        builder.Property(x => x.Brightness)
            .HasColumnName("brightness")
            .IsRequired();

        // distance
        builder.Property(x => x.Distance)
            .HasColumnName("distance")
            .IsRequired();

        // прямое восхождение и Склонение
        builder.Property(x => x.RightAscension).
            HasColumnName("right_ascension")
            .IsRequired();
        
        builder.Property(x => x.Declination).
            HasColumnName("declination")
            .IsRequired();
        
        // brightness (double)
        builder.Property(x => x.ConstellationId)
            .HasColumnName("constellation_id")
            .IsRequired();

        builder.Property(x => x.ObjectTypeId)
            .HasColumnName("object_type_id");

        builder.Property(x => x.StarColorId)
            .HasColumnName("star_color_id");
        
        builder.HasOne(x => x.Constellation).WithMany(c => c.AstroObjects).HasForeignKey(x => x.ConstellationId);
        builder.HasOne(x => x.ObjectType).WithMany(t => t.AstroObjects).HasForeignKey(x => x.ObjectTypeId);
        builder.HasOne(x => x.StarColor).WithMany(sc => sc.AstroObjects).HasForeignKey(x => x.StarColorId).IsRequired(false);

    }
}