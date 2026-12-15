using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Abstraction;

public interface IMessageService
{
    Task<bool> CreateContactMessage(int userId, string text, CancellationToken ct = default);
    Task<IReadOnlyList<ContactMessageDetail>> GetContactMessages(CancellationToken ct = default);
    Task<bool> DeleteContactMessage(int id, CancellationToken ct = default);
}
