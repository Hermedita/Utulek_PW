namespace Shelter_Hervas.Domain.Entities.Interfaces.Repository;

public interface IBreedRepository : IRepository<Breed, int>
{
    //GetFilterByBreedIdAsync	Vrátí listing filtrovaný po parametru „breed“
    Task<IReadOnlyList<AnimalListing>> GetListingsByBreedIdAsync(int breedId, bool onlyActive = false, CancellationToken ct = default);
 
    // SpeciesExistsAsync - Species MUSÍ existovat, aby se mohl vytvořit breed
    Task<bool> SpeciesExistsAsync(int speciesId, CancellationToken ct = default);
 
    //safe delete
    Task<bool> IsInUseAsync(int breedId, CancellationToken ct = default);
    
    //save
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}