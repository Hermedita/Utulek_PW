using System.ComponentModel.DataAnnotations;

namespace Shelter_Hervas.Domain.Entities;

public class ContactMessage : Entity<int>
{
    public required string Text { get; set; }
    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int UserId { get; set; }
}