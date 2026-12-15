using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;
using Shelter_Hervas.Infrastructure.Database;

namespace Shelter_Hervas.Infrastructure.Repository;

public class AnimalListingRepository : IAnimalListingRepository
{
    public readonly ShelterDbContext _context;
    public readonly DbSet<AnimalListing> _listings;

    public AnimalListingRepository(ShelterDbContext context)
    {
        _context = context;
        _listings = context.AnimalListings;
    }

    public async Task<AnimalListing?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _listings.FirstOrDefaultAsync(l => l.Id == id, ct);
 
    public async Task<AnimalListing?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default) =>
        await WithDetails(_listings.AsNoTracking()).FirstOrDefaultAsync(l => l.Id == id, ct);
 
    public async Task<IReadOnlyList<AnimalListing>> GetAllAsync(CancellationToken ct = default) =>
        await _listings.AsNoTracking().OrderByDescending(l => l.Id).ToListAsync(ct);
 
    public async Task<IReadOnlyList<AnimalListing>> GetAllWithDetailsAsync(bool onlyActive = false, CancellationToken ct = default)
    {
        var query = WithDetails(_listings.AsNoTracking());
 
        if (onlyActive)
        {
            query = query.Where(l => l.ListingStatus == ListingStatus.Active);
        }
 
        return await query.OrderByDescending(l => l.Id).ToListAsync(ct);
    }
 
    public async Task<IReadOnlyList<AnimalListing>> FindAsync(Expression<Func<AnimalListing, bool>> predicate, CancellationToken ct = default) =>
        await WithDetails(_listings.AsNoTracking()).Where(predicate).OrderByDescending(l => l.Id).ToListAsync(ct);
 
    public async Task AddAsync(AnimalListing entity, CancellationToken ct = default) =>
        await _listings.AddAsync(entity, ct);
 
    public void Update(AnimalListing entity) => _listings.Update(entity);
    
    public void Remove(AnimalListing entity) => _listings.Remove(entity);
 
    public async Task<bool> AnimalExistsAsync(int animalId, CancellationToken ct = default) =>
        await _context.Set<Animal>().AnyAsync(a => a.Id == animalId, ct);
 
    public async Task<bool> LocationExistsAsync(int locationId, CancellationToken ct = default) =>
        await _context.Set<Location>().AnyAsync(l => l.Id == locationId, ct);
 
    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
 
    private static IQueryable<AnimalListing> WithDetails(IQueryable<AnimalListing> query) =>
        query
            .Include(l => l.Animal).ThenInclude(a => a.Species)
            .Include(l => l.Animal).ThenInclude(a => a.Breed)
            .Include(l => l.Location);
    /*
CreateAnimalListing	Vytvoří a uloží nový listing + napojí entitu animal + vybere z existujících lokací.
GetAnimalListing	Basic GET
UpdateAnimalListing	Upraví existující listing (obrázek,description aj.)
UpdateListingStatus 	Aktivuje nebo deaktivuje stav listingu.
DeleteAnimalListing	Bezpečně odstraní listing. NEODSTRANÍ ANIMAL.
GetListingById	Načte údaje o vybraném listingu podle jeho ID.
     */
}