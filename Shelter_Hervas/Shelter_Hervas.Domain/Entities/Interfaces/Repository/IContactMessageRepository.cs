using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Domain.Entities.Interfaces.Repository;

public sealed record ContactMessageDetail(
    int Id,
    string Text,
    DateTime CreatedAt,
    int UserId,
    string UserName,
    string Email);

public interface IContactMessageRepository : IRepository<ContactMessage, int>
{
    Task<IReadOnlyList<ContactMessageDetail>> GetAllWithSenderAsync(CancellationToken ct = default);
    Task<bool> UserExistsAsync(int userId, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

