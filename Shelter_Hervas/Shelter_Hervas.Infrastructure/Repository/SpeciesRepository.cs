using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;
using Shelter_Hervas.Infrastructure.Database;

namespace Shelter_Hervas.Infrastructure.Repository;

public class SpeciesRepository : ISpeciesRepository
{
    private readonly ShelterDbContext _context;
    private readonly DbSet<Species> _species;
    public SpeciesRepository(ShelterDbContext context)
    {
        _context = context;
        _species = _context.Species;
    }
    public async Task<Species?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _species.FirstOrDefaultAsync(s => s.Id == id, ct);
 
    public async Task<IReadOnlyList<Species>> GetAllAsync(CancellationToken ct = default) =>
        await _species.AsNoTracking().OrderBy(s => s.SpeciesName).ToListAsync(ct);
 
    public async Task<IReadOnlyList<Species>> FindAsync(Expression<Func<Species, bool>> predicate, CancellationToken ct = default) =>
        await _species.AsNoTracking().Where(predicate).ToListAsync(ct);
 
    public async Task AddAsync(Species entity, CancellationToken ct = default) =>
        await _species.AddAsync(entity, ct);
 
    public void Update(Species entity) => _species.Update(entity);
 
    public void Remove(Species entity) => _species.Remove(entity);
 
    public async Task<IReadOnlyList<AnimalListing>> GetListingsBySpeciesIdAsync(
        int speciesId, bool onlyActive = false, CancellationToken ct = default)
    {
        var query = _context.Set<AnimalListing>()
            .AsNoTracking()
            .Include(l => l.Animal)
            .Include(l => l.Location)
            .Where(l => l.Animal.SpeciesId == speciesId);
 
        if (onlyActive)
        {
            query = query.Where(l => l.ListingStatus == ListingStatus.Active);
        }
 
        return await query.ToListAsync(ct);
    }
 
    public async Task<bool> IsInUseAsync(int speciesId, CancellationToken ct = default) =>
        await _context.Set<Animal>().AnyAsync(a => a.SpeciesId == speciesId, ct) ||
        await _context.Set<Breed>().AnyAsync(b => b.SpeciesId == speciesId, ct);
 
    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}