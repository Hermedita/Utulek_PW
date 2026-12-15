using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Application.Abstraction;

public interface ILocationService
{
    // GetLocations	Zpřístupní seznam lokalit a údaje pro výběrové seznamy.
    Task<IReadOnlyList<Location>> GetLocations(CancellationToken ct = default);
    
    // CreateLocation	Přidá novou lokalitu.	
    Task<Location?> CreateLocation(string place, CancellationToken ct = default);
    
    // UpdateLocation	Aktualizuje lokalitu.	
    Task<bool> UpdateLocation(int locationId, string place, CancellationToken ct = default);
    
    // DeleteLocation	Odstraní vybranou lokalitu.	
    Task<bool> DeleteLocation(int locationId, CancellationToken ct = default);
    
}