using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Domain.Entities.Interfaces.Repository;

public interface IAdoptionRequestRepository : IRepository<AdoptionRequest, int>
{
    Task<IReadOnlyList<AdoptionRequest>> GetAllWithDetailsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<AdoptionRequest>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<IReadOnlyList<AdoptionRequest>> GetExpiredStatusRequestsAsync(DateTime cutoffUtc, CancellationToken ct = default);
    Task<bool> HasRequestAsync(int userId, int animalId, IReadOnlyCollection<RequestStatus> statuses, CancellationToken ct = default);
    // Anonymized (deleted) accounts do not count.
    Task<bool> UserExistsAsync(int userId, CancellationToken ct = default);
    Task<Animal?> GetAnimalAsync(int animalId, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}