using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;
using Shelter_Hervas.Infrastructure.Database;

namespace Shelter_Hervas.Infrastructure.Repository;

public class AdoptionRepository : IAdoptionRepository
{
    private readonly ShelterDbContext _context;
    private readonly DbSet<Adoption> _adoptions;
 
    public AdoptionRepository(ShelterDbContext context)
    {
        _context = context;
        _adoptions = context.Adoptions;
    }
 
    public async Task<Adoption?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await WithDetails(_adoptions).FirstOrDefaultAsync(a => a.Id == id, ct);
 
    public async Task<IReadOnlyList<Adoption>> GetAllAsync(CancellationToken ct = default) =>
        await _adoptions.AsNoTracking().OrderByDescending(a => a.Id).ToListAsync(ct);
 
    public async Task<IReadOnlyList<Adoption>> GetAllWithDetailsAsync(CancellationToken ct = default) =>
        await WithDetails(_adoptions.AsNoTracking()).OrderByDescending(a => a.Id).ToListAsync(ct);
 
    public async Task<IReadOnlyList<Adoption>> FindAsync(Expression<Func<Adoption, bool>> predicate, CancellationToken ct = default) =>
        await WithDetails(_adoptions.AsNoTracking()).Where(predicate).OrderByDescending(a => a.Id).ToListAsync(ct);
 
    public async Task AddAsync(Adoption entity, CancellationToken ct = default) =>
        await _adoptions.AddAsync(entity, ct);
 
    public void Update(Adoption entity) => _adoptions.Update(entity);
 
    public void Remove(Adoption entity) => _adoptions.Remove(entity);
 
    public async Task<Adoption?> GetByAdoptionRequestIdAsync(int adoptionRequestId, CancellationToken ct = default) =>
        await _adoptions.AsNoTracking().FirstOrDefaultAsync(a => a.AdoptionRequestId == adoptionRequestId, ct);
 
    public async Task<AdoptionRequest?> GetAdoptionRequestAsync(int adoptionRequestId, CancellationToken ct = default) =>
        await _context.Set<AdoptionRequest>().AsNoTracking().FirstOrDefaultAsync(r => r.Id == adoptionRequestId, ct);
 
    public async Task<bool> TrySaveChangesAsync(CancellationToken ct = default)
    {
        try{await _context.SaveChangesAsync(ct);return true;}
        catch (DbUpdateException){return false;}
    }
 
    private static IQueryable<Adoption> WithDetails(IQueryable<Adoption> query) =>
        query.Include(a => a.AdoptionRequest).ThenInclude(r => r.Animal);
}
