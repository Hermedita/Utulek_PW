using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class SpeciesService : ISpeciesService
{
    private const int MaxNameLength = 100;
    private readonly ISpeciesRepository _speciesRepository;
 
    public SpeciesService(ISpeciesRepository speciesRepository)
    {
        _speciesRepository = speciesRepository;
    }
    // GetSpecies   Get Species
    public Task<IReadOnlyList<Species>> GetSpecies(CancellationToken ct = default) =>
        _speciesRepository.GetAllAsync(ct);
    
    // AddSpecies	Přidá species (ověř, že už neexistuje)
    public async Task<Species?> AddSpecies(string speciesName, CancellationToken ct = default)
    {
        if (!TryNormalize(speciesName, out var name) || await NameExists(name, excludeId: null, ct))
        {
            return null;
        }
 
        var species = new Species { SpeciesName = name };
        await _speciesRepository.AddAsync(species, ct);
        await _speciesRepository.SaveChangesAsync(ct);
        return species;
    }
    
    // UpdateSpecies	Upravit species (SpeciesName)
    public async Task<bool> UpdateSpecies(int speciesId, string speciesName, CancellationToken ct = default)
    {
        if (!TryNormalize(speciesName, out var name))
        {
            return false;
        }
 
        var species = await _speciesRepository.GetByIdAsync(speciesId, ct);
        if (species is null || await NameExists(name, excludeId: speciesId, ct))
        {
            return false;
        }
 
        species.SpeciesName = name;
        _speciesRepository.Update(species);
        await _speciesRepository.SaveChangesAsync(ct);
        return true;
    }
    
    // DeleteSpecies	Bezpečně odstraní species
    public async Task<bool> DeleteSpecies(int speciesId, CancellationToken ct = default)
    {
        var species = await _speciesRepository.GetByIdAsync(speciesId, ct);
        if (species is null || await _speciesRepository.IsInUseAsync(speciesId, ct))
        {
            return false;
        }
 
        _speciesRepository.Remove(species);
        await _speciesRepository.SaveChangesAsync(ct);
        return true;
    }
    
    // Vrátí listing filtrovaný po parametru „species“
    public async Task<IReadOnlyList<AnimalListing>?> GetFilterBySpeciesId(
        int speciesId, bool onlyActive = false, CancellationToken ct = default)
    {
        if (await _speciesRepository.GetByIdAsync(speciesId, ct) is null)
        {
            return null;
        }
 
        return await _speciesRepository.GetListingsBySpeciesIdAsync(speciesId, onlyActive, ct);
    }
    
    /// //////////////////////////////////////////////////////////////////////////////////////////////////////

 
    private static bool TryNormalize(string? input, out string name)
    {
        name = input?.Trim() ?? string.Empty;
        return name.Length > 0 && name.Length <= MaxNameLength;
    }
 
    // Case-insensitive duplicate check, optionally ignoring the species being edited.
    private async Task<bool> NameExists(string name, int? excludeId, CancellationToken ct)
    {
        var lowered = name.ToLower();
        var matches = await _speciesRepository.FindAsync(s => s.SpeciesName.ToLower() == lowered, ct);
        return matches.Any(s => s.Id != excludeId);
    }
}