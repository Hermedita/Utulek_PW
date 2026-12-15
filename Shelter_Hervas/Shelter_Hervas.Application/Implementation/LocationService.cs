using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class LocationService : ILocationService
{
    private const int MaxPlaceLength = 250;
    private readonly ILocationRepository _locationRepository;
    public LocationService(ILocationRepository locationRepository)
    {
        _locationRepository = locationRepository;
    }
    
    // GetLocations	Zpřístupní seznam lokalit a údaje pro výběrové seznamy.
    public Task<IReadOnlyList<Location>> GetLocations(CancellationToken ct = default) =>
        _locationRepository.GetAllAsync(ct);
 
    public async Task<Location?> CreateLocation(string place, CancellationToken ct = default)
    {
        if (!TryNormalize(place, out var name) || await PlaceExists(name, excludeId: null, ct))
        {
            return null;
        }
 
        var location = new Location { Place = name };
        await _locationRepository.AddAsync(location, ct);
        await _locationRepository.SaveChangesAsync(ct);
        return location;
    }
    
    // UpdateLocation	Aktualizuje lokalitu.	
    public async Task<bool> UpdateLocation(int locationId, string place, CancellationToken ct = default)
    {
        if (!TryNormalize(place, out var name))
        {
            return false;
        }
 
        var location = await _locationRepository.GetByIdAsync(locationId, ct);
        if (location is null || await PlaceExists(name, excludeId: locationId, ct))
        {
            return false;
        }
 
        location.Place = name;
        _locationRepository.Update(location);
        await _locationRepository.SaveChangesAsync(ct);
        return true;
    }
    
    // DeleteLocation	Odstraní vybranou lokalitu.
    public async Task<bool> DeleteLocation(int locationId, CancellationToken ct = default)
    {
        var location = await _locationRepository.GetByIdAsync(locationId, ct);
        if (location is null || await _locationRepository.IsInUseAsync(locationId, ct))
        {
            return false;
        }
 
        _locationRepository.Remove(location);
        await _locationRepository.SaveChangesAsync(ct);
        return true;
    }
    
    // //////////////////////////////////////////////////////////////////////////////////////////////////
    // Duplicate check
    private async Task<bool> PlaceExists(string name, int? excludeId, CancellationToken ct)
    {
        var lowered = name.ToLower();
        var matches = await _locationRepository.FindAsync(l => l.Place.ToLower() == lowered, ct);
        return matches.Any(l => l.Id != excludeId);
    }
    
    private static bool TryNormalize(string? input, out string name)
    {
        name = input?.Trim() ?? string.Empty;
        return name.Length > 0 && name.Length <= MaxPlaceLength;
    }
    
}