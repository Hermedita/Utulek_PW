using Shelter_Hervas.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shelter_Hervas.Infrastructure.Identity;

namespace Shelter_Hervas.Infrastructure.Database.Configuration;

public class AnimalListingConfiguration : IEntityTypeConfiguration<AnimalListing>
{
    public void Configure(EntityTypeBuilder<AnimalListing> builder)
    {
        builder.Property(al => al.ListingStatus)
            .IsRequired();
 
        builder.Property(al => al.Description)
            .HasMaxLength(1000);
 
        builder.Property(al => al.Image)
            .HasMaxLength(500);
        
        builder.Property(al => al.Intro)
            .HasMaxLength(500);
        
        builder.Property(al => al.Care)
            .HasMaxLength(500);
        
        builder.HasOne(al => al.Animal)
            .WithMany(a => a.AnimalListings)
            .HasForeignKey(al => al.AnimalId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
 
        builder.HasOne(al => al.Location)
            .WithMany(l => l.AnimalListings)
            .HasForeignKey(al => al.LocationId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);
        
    }
}