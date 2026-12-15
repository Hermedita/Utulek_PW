using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;
using Shelter_Hervas.Infrastructure.Database;

namespace Shelter_Hervas.Infrastructure.Repository;

public class LocationRepository : ILocationRepository
{
    private readonly ShelterDbContext _context;
    private readonly DbSet<Location> _locations;
    public LocationRepository(ShelterDbContext context)
    {
        _context = context;
        _locations = _context.Locations;
    }
    
    public async Task<Location?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _locations.FirstOrDefaultAsync(l => l.Id == id, ct);
 
    public async Task<IReadOnlyList<Location>> GetAllAsync(CancellationToken ct = default) =>
        await _locations.AsNoTracking().OrderBy(l => l.Place).ToListAsync(ct);
 
    public async Task<IReadOnlyList<Location>> FindAsync(Expression<Func<Location, bool>> predicate, CancellationToken ct = default) =>
        await _locations.AsNoTracking().Where(predicate).ToListAsync(ct);
 
    public async Task AddAsync(Location entity, CancellationToken ct = default) =>
        await _locations.AddAsync(entity, ct);
 
    public void Update(Location entity) => _locations.Update(entity);
 
    public void Remove(Location entity) => _locations.Remove(entity);
 
    public async Task<bool> IsInUseAsync(int locationId, CancellationToken ct = default) =>
        await _context.Set<AnimalListing>().AnyAsync(l => l.LocationId == locationId, ct);
 
    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}