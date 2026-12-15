using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;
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
        _animals = _context.Animals;
    }
    public async Task<Animal?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _animals
            .Include(a => a.Species)
            .Include(a => a.Breed)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
 
    public async Task<IReadOnlyList<Animal>> GetAllAsync(CancellationToken ct = default) =>
        await _animals.AsNoTracking()
            .Include(a => a.Species)
            .Include(a => a.Breed)
            .OrderBy(a => a.Name)
            .ToListAsync(ct);
 
    public async Task<IReadOnlyList<Animal>> FindAsync(Expression<Func<Animal, bool>> predicate, CancellationToken ct = default) =>
        await _animals.AsNoTracking()
            .Include(a => a.Species)
            .Include(a => a.Breed)
            .Where(predicate)
            .OrderBy(a => a.Name)
            .ToListAsync(ct);
 
    public async Task AddAsync(Animal entity, CancellationToken ct = default) =>
        await _animals.AddAsync(entity, ct);
 
    public void Update(Animal entity) => _animals.Update(entity);
 
    public void Remove(Animal entity) => _animals.Remove(entity);
 
    public async Task<IReadOnlyList<AnimalListing>> GetListingsByGenderAsync(
        GenderEnum gender, bool onlyActive = false, CancellationToken ct = default)
    {
        var query = _context.Set<AnimalListing>()
            .AsNoTracking()
            .Include(l => l.Animal)
            .Include(l => l.Location)
            .Where(l => l.Animal.Gender == gender);
 
        if (onlyActive)
        {
            query = query.Where(l => l.ListingStatus == ListingStatus.Active);
        }
 
        return await query.ToListAsync(ct);
    }
 
    public async Task<bool> SpeciesExistsAsync(int speciesId, CancellationToken ct = default) =>
        await _context.Set<Species>().AnyAsync(s => s.Id == speciesId, ct);
 
    public async Task<bool> BreedBelongsToSpeciesAsync(int breedId, int speciesId, CancellationToken ct = default) =>
        await _context.Set<Breed>().AnyAsync(b => b.Id == breedId && b.SpeciesId == speciesId, ct);
 
    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}