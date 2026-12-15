using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class BreedService : IBreedService
{
    private const int MaxNameLength = 100;
    private readonly IBreedRepository _breedRepository;
 
    public BreedService(IBreedRepository breedRepository)
    {
        _breedRepository = breedRepository;
    }
 
    public Task<Breed?> GetBreed(int breedId, CancellationToken ct = default) =>
        _breedRepository.GetByIdAsync(breedId, ct);
 
    public Task<IReadOnlyList<Breed>> GetBreeds(int? speciesId = null, CancellationToken ct = default) =>
        speciesId is null
            ? _breedRepository.GetAllAsync(ct)
            : _breedRepository.FindAsync(b => b.SpeciesId == speciesId, ct);
 
    public async Task<Breed?> CreateBreed(int speciesId, string breedName, CancellationToken ct = default)
    {
        if (!TryNormalize(breedName, out var name) ||
            !await _breedRepository.SpeciesExistsAsync(speciesId, ct) ||
            await NameExistsInSpecies(speciesId, name, excludeId: null, ct))
        {
            return null;
        }
 
        var breed = new Breed { BreedName = name, SpeciesId = speciesId };
        await _breedRepository.AddAsync(breed, ct);
        await _breedRepository.SaveChangesAsync(ct);
        return breed;
    }
 
    public async Task<bool> UpdateBreed(int breedId, string breedName, CancellationToken ct = default)
    {
        if (!TryNormalize(breedName, out var name))
        {
            return false;
        }
 
        var breed = await _breedRepository.GetByIdAsync(breedId, ct);
        if (breed is null || await NameExistsInSpecies(breed.SpeciesId, name, excludeId: breedId, ct))
        {
            return false;
        }
 
        breed.BreedName = name;
        _breedRepository.Update(breed);
        await _breedRepository.SaveChangesAsync(ct);
        return true;
    }
 
    public async Task<bool> DeleteBreed(int breedId, CancellationToken ct = default)
    {
        var breed = await _breedRepository.GetByIdAsync(breedId, ct);
        if (breed is null || await _breedRepository.IsInUseAsync(breedId, ct))
        {
            return false;
        }
 
        _breedRepository.Remove(breed);
        await _breedRepository.SaveChangesAsync(ct);
        return true;
    }
 
    public async Task<IReadOnlyList<AnimalListing>?> GetFilterByBreedId(
        int breedId, bool onlyActive = false, CancellationToken ct = default)
    {
        if (await _breedRepository.GetByIdAsync(breedId, ct) is null)
        {
            return null;
        }
 
        return await _breedRepository.GetListingsByBreedIdAsync(breedId, onlyActive, ct);
    }
 
    private static bool TryNormalize(string? input, out string name)
    {
        name = input?.Trim() ?? string.Empty;
        return name.Length > 0 && name.Length <= MaxNameLength;
    }
 
    // (víc species může mít stejné breedname) (jedno species by nemělo mít breedname vícekrát)
    private async Task<bool> NameExistsInSpecies(int speciesId, string name, int? excludeId, CancellationToken ct)
    {
        var lowered = name.ToLower();
        var matches = await _breedRepository.FindAsync(
            b => b.SpeciesId == speciesId && b.BreedName.ToLower() == lowered, ct);
        return matches.Any(b => b.Id != excludeId);
    }
}