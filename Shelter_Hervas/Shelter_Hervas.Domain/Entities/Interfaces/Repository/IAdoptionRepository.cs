namespace Shelter_Hervas.Domain.Entities.Interfaces.Repository;

public interface IAdoptionRepository : IRepository<Adoption, int>
{
    Task<IReadOnlyList<Adoption>> GetAllWithDetailsAsync(CancellationToken ct = default);
    Task<Adoption?> GetByAdoptionRequestIdAsync(int adoptionRequestId, CancellationToken ct = default);
    Task<AdoptionRequest?> GetAdoptionRequestAsync(int adoptionRequestId, CancellationToken ct = default);
    Task<bool> TrySaveChangesAsync(CancellationToken ct = default);
}