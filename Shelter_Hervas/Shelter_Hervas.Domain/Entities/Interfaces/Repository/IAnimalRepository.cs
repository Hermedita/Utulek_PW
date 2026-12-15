using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces;

namespace Shelter_Hervas.Domain.Entities.Interfaces.Repository;

public interface IAnimalRepository : IRepository<Animal, int>
{
    // GetListingsByGenderAsync
    Task<IReadOnlyList<AnimalListing>> GetListingsByGenderAsync(GenderEnum gender, bool onlyActive = false, CancellationToken ct = default);
 
    // kontrola species
    Task<bool> SpeciesExistsAsync(int speciesId, CancellationToken ct = default);
 
    // kontrola breed-species vztahu
    Task<bool> BreedBelongsToSpeciesAsync(int breedId, int speciesId, CancellationToken ct = default);

    //safe delete
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

