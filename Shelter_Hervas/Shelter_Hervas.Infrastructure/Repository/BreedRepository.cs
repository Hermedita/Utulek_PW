using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;
using Shelter_Hervas.Infrastructure.Database;

namespace Shelter_Hervas.Infrastructure.Repository;

public class BreedRepository : IBreedRepository
{
    private readonly ShelterDbContext _context;
    private readonly DbSet<Breed> _breeds;

    public BreedRepository(ShelterDbContext context)
    {
        _context = context;
        _breeds = context.Breeds;
    }
    
    //GET
    public async Task<Breed?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _breeds.Include(b => b.Species).FirstOrDefaultAsync(b => b.Id == id, ct);
 
    public async Task<IReadOnlyList<Breed>> GetAllAsync(CancellationToken ct = default) =>
        await _breeds.AsNoTracking()
            .Include(b => b.Species)
            .OrderBy(b => b.Species.SpeciesName)
            .ThenBy(b => b.BreedName)
            .ToListAsync(ct);
    
    //FILTR
    public async Task<IReadOnlyList<Breed>> FindAsync(Expression<Func<Breed, bool>> predicate, CancellationToken ct = default) =>
        await _breeds.AsNoTracking()
            .Include(b => b.Species)
            .Where(predicate)
            .OrderBy(b => b.BreedName)
            .ToListAsync(ct);
    
    //CREATE
    public async Task AddAsync(Breed entity, CancellationToken ct = default) =>
        await _breeds.AddAsync(entity, ct);
    
    //UPDATE
    public void Update(Breed entity) => _breeds.Update(entity);
    
    //DELETE
    public void Remove(Breed entity) => _breeds.Remove(entity);
    
 //GeListingsByBreedIdAsync	Vrátí listing filtrovaný po parametru „breed“
    public async Task<IReadOnlyList<AnimalListing>> GetListingsByBreedIdAsync(
        int breedId, bool onlyActive = false, CancellationToken ct = default)
    {
        var query = _context.Set<AnimalListing>()
            .AsNoTracking()
            .Include(l => l.Animal)
            .Include(l => l.Location)
            .Where(l => l.Animal.BreedId == breedId);
 
        if (onlyActive)
        {
            query = query.Where(l => l.ListingStatus == ListingStatus.Active);
        }
 
        return await query.ToListAsync(ct);
    }
    
    //SpeciesExistsAsync - Species MUSÍ existovat, aby se mohl vytvořit breed
    public async Task<bool> SpeciesExistsAsync(int speciesId, CancellationToken ct = default) =>
        await _context.Set<Species>().AnyAsync(s => s.Id == speciesId, ct);
    
    /// ///////////////////////////////////////////////////////////////////////////////////////
    
    public async Task<bool> IsInUseAsync(int breedId, CancellationToken ct = default) =>
        await _context.Set<Animal>().AnyAsync(a => a.BreedId == breedId, ct);
 
    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);

}