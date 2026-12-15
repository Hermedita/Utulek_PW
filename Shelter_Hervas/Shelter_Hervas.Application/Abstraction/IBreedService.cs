using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Application.Abstraction;

public interface IBreedService
{
    // 1 breed se species
    Task<Breed?> GetBreed(int breedId, CancellationToken ct = default);
 
    Task<IReadOnlyList<Breed>> GetBreeds(int? speciesId = null, CancellationToken ct = default);
 
    // Pridat breed k species
    Task<Breed?> CreateBreed(int speciesId, string breedName, CancellationToken ct = default);
 
    // Prejmenovani breed
    Task<bool> UpdateBreed(int breedId, string breedName, CancellationToken ct = default);
 
    // Safe delete
    Task<bool> DeleteBreed(int breedId, CancellationToken ct = default);
 
    // AnimalListing filtered by breed
    Task<IReadOnlyList<AnimalListing>?> GetFilterByBreedId(int breedId, bool onlyActive = false, CancellationToken ct = default);
}