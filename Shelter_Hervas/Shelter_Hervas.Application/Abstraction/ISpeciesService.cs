using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Application.Abstraction;

public interface ISpeciesService
{
    // GetSpecies   Get Species
    Task<IReadOnlyList<Species>> GetSpecies(CancellationToken ct = default);
 
    // AddSpecies	Přidá species (ověř, že už neexistuje)
    Task<Species?> AddSpecies(string speciesName, CancellationToken ct = default);
 
    // UpdateSpecies	Upravit species (SpeciesName)
    Task<bool> UpdateSpecies(int speciesId, string speciesName, CancellationToken ct = default);
 
    // DeleteSpecies	Bezpečně odstraní species
    Task<bool> DeleteSpecies(int speciesId, CancellationToken ct = default);
 
    // Vrátí listing filtrovaný po parametru „species“
    Task<IReadOnlyList<AnimalListing>?> GetFilterBySpeciesId(int speciesId, bool onlyActive = false, CancellationToken ct = default);
}