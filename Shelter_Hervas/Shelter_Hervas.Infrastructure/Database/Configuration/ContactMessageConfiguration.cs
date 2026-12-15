using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Infrastructure.Identity;

namespace Shelter_Hervas.Infrastructure.Database.Configuration;

public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.Property(message => message.Text)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(message => message.CreatedAt)
            .IsRequired();

        builder.HasOne<User>()
            .WithMany(u => u.ContactMessages)
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }
}
