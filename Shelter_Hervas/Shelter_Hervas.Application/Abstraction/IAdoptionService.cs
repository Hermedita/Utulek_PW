using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Application.Abstraction;

public interface IAdoptionService
{
    Task<Adoption?> CreateAdoption(int adoptionRequestId, CancellationToken ct = default);
    Task<IReadOnlyList<Adoption>> GetAdoptions(CancellationToken ct = default);
}