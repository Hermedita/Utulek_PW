using Shelter_Hervas.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shelter_Hervas.Infrastructure.Identity;

namespace Shelter_Hervas.Infrastructure.Database.Configuration;

public class DonationConfiguration : IEntityTypeConfiguration<Donation>
{
    public void Configure(EntityTypeBuilder<Donation> builder)
    {
        builder.HasOne<User>()
            .WithMany(u => u.Donations)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
 
        builder.HasOne(d => d.Payment)
            .WithOne(p => p.Donation)
            .HasForeignKey<Donation>(d => d.PaymentId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }
}