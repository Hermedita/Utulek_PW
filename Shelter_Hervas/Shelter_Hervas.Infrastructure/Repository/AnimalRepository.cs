using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;
using Shelter_Hervas.Infrastructure.Database;

namespace Shelter_Hervas.Infrastructure.Repository;

public class AnimalRepository : IAnimalRepository
{
    private readonly ShelterDbContext _context;
    private readonly DbSet<Animal> _animals;

    public AnimalRepository(ShelterDbContext context)
    {
        _context = context;
        _animals = context.Animals;
    }

    public async Task<Animal?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _animals.Include(a => a.Species).Include(a => a.Breed).SingleOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<Animal>> GetAllAsync(CancellationToken ct = default)
        => await _animals.AsNoTracking().Include(a => a.Species).Include(a => a.Breed).OrderBy(a => a.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<Animal>> FindAsync(Expression<Func<Animal, bool>> predicate, CancellationToken ct = default)
        => await _animals.AsNoTracking().Where(predicate).ToListAsync(ct);

    public async Task AddAsync(Animal entity, CancellationToken ct = default)
        => await _animals.AddAsync(entity, ct);

    public void Update(Animal entity) => _animals.Update(entity);

    public void Remove(Animal entity) => _animals.Remove(entity);

    public async Task RemoveRelatedDataAsync(int animalId)
    {
        var requestIds = await _context.AdoptionRequests
            .Where(request => request.AnimalId == animalId)
            .Select(request => request.Id)
            .ToListAsync();

        var adoptions = await _context.Adoptions
            .Where(adoption => requestIds.Contains(adoption.AdoptionRequestId))
            .ToListAsync();
        _context.Adoptions.RemoveRange(adoptions);

        var requests = await _context.AdoptionRequests
            .Where(request => request.AnimalId == animalId)
            .ToListAsync();
        _context.AdoptionRequests.RemoveRange(requests);

        var listings = await _context.AnimalListings
            .Where(listing => listing.AnimalId == animalId)
            .ToListAsync();
        _context.AnimalListings.RemoveRange(listings);
    }

    public Task SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
}
