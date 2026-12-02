using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Infrastructure.Database.Configuration;

public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.Property(message => message.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(message => message.Email)
            .HasMaxLength(254)
            .IsRequired();

        builder.Property(message => message.Text)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(message => message.CreatedAt)
            .IsRequired();
    }
}
