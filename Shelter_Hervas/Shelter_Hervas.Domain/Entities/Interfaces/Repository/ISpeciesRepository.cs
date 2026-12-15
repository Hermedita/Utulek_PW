using Shelter_Hervas.Domain.Entities.Interfaces;

namespace Shelter_Hervas.Domain.Entities.Interfaces.Repository;

public interface ISpeciesRepository : IRepository<Species, int>
{
    // IsUniqueCheck
    Task<IReadOnlyList<AnimalListing>> GetListingsBySpeciesIdAsync(int speciesId, bool onlyActive = false, CancellationToken ct = default);
    //safe delete
    Task<bool> IsInUseAsync(int speciesId, CancellationToken ct = default);
    //save
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}