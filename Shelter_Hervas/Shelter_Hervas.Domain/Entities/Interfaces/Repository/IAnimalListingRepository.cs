namespace Shelter_Hervas.Domain.Entities.Interfaces.Repository;

public interface IAnimalListingRepository : IRepository<AnimalListing, int>
{
    // GetOne
    Task<AnimalListing?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
 
    // GetAll
    Task<IReadOnlyList<AnimalListing>> GetAllWithDetailsAsync(bool onlyActive = false, CancellationToken ct = default);
 
    // kontrola existenci
    Task<bool> AnimalExistsAsync(int animalId, CancellationToken ct = default);
    Task<bool> LocationExistsAsync(int locationId, CancellationToken ct = default);
    
    //save
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    
    // CreateAnimalListing	Vytvoří a uloží nový listing + napojí entitu animal + vybere z existujících lokací.
    // GetAnimalListing	    Basic GET
    // UpdateAnimalListing	Upraví existující listing (obrázek,description aj.)
    // UpdateListingStatus 	Aktivuje nebo deaktivuje stav listingu.
    // DeleteAnimalListing	Bezpečně odstraní listing. NEODSTRANÍ ANIMAL.
    // GetListingById	    Načte údaje o vybraném listingu podle jeho ID.
    
}