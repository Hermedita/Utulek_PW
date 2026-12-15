using Shelter_Hervas.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Infrastructure.Identity;

namespace Shelter_Hervas.Infrastructure.Database.Configuration;

public class AdoptionRequestConfiguration : IEntityTypeConfiguration<AdoptionRequest>
{
    public void Configure(EntityTypeBuilder<AdoptionRequest> builder)
    {
        builder.Property(ar => ar.RequestStatus)
            .IsRequired()
            .HasDefaultValue(RequestStatus.NotRequested);
 
        builder.HasOne(ar => ar.Animal)
            .WithMany(a => a.AdoptionRequests)
            .HasForeignKey(ar => ar.AnimalId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        
        builder.HasOne<User>()
            .WithMany(u => u.AdoptionRequests)
            .HasForeignKey(ar => ar.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
    
}