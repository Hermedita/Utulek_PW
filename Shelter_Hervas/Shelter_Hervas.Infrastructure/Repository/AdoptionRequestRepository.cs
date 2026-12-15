using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;
using Shelter_Hervas.Infrastructure.Database;
using Shelter_Hervas.Infrastructure.Identity;

namespace Shelter_Hervas.Infrastructure.Repository;

public class AdoptionRequestRepository : IAdoptionRequestRepository
{
    private readonly ShelterDbContext _context;
    private readonly DbSet<AdoptionRequest> _requests;
 
    public AdoptionRequestRepository(ShelterDbContext context)
    {
        _context = context;
        _requests = context.AdoptionRequests; // use context.AdoptionRequests if your context exposes it
    }
 
    public async Task<AdoptionRequest?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _requests.FirstOrDefaultAsync(r => r.Id == id, ct);
 
    public async Task<IReadOnlyList<AdoptionRequest>> GetAllAsync(CancellationToken ct = default) =>
        await _requests.AsNoTracking().OrderByDescending(r => r.Id).ToListAsync(ct);
 
    public async Task<IReadOnlyList<AdoptionRequest>> GetAllWithDetailsAsync(CancellationToken ct = default) =>
        await WithDetails(_requests.AsNoTracking()).OrderByDescending(r => r.Id).ToListAsync(ct);
 
    public async Task<IReadOnlyList<AdoptionRequest>> FindAsync(Expression<Func<AdoptionRequest, bool>> predicate, CancellationToken ct = default) =>
        await WithDetails(_requests.AsNoTracking()).Where(predicate).OrderByDescending(r => r.Id).ToListAsync(ct);
 
    public async Task<IReadOnlyList<AdoptionRequest>> GetByUserIdAsync(int userId, CancellationToken ct = default) =>
        await FindAsync(r => r.UserId == userId, ct);
 
    public async Task AddAsync(AdoptionRequest entity, CancellationToken ct = default) =>
        await _requests.AddAsync(entity, ct);
 
    public void Update(AdoptionRequest entity) => _requests.Update(entity);
 
    public void Remove(AdoptionRequest entity) => _requests.Remove(entity);
 
    public async Task<IReadOnlyList<AdoptionRequest>> GetExpiredStatusRequestsAsync(DateTime cutoffUtc, CancellationToken ct = default) =>
        await _requests
            .Where(r => (
                        r.RequestStatus == RequestStatus.Accepted ||
                        r.RequestStatus == RequestStatus.Rejected || 
                        r.RequestStatus == RequestStatus.Cancelled) &&
                        r.RequestStatusChangedAt != null && 
                        r.RequestStatusChangedAt <= cutoffUtc)
            .ToListAsync(ct);
 
    public async Task<bool> HasRequestAsync(
        int userId, int animalId, IReadOnlyCollection<RequestStatus> statuses, CancellationToken ct = default) =>
        await _requests.AnyAsync(
            r => r.UserId == userId && r.AnimalId == animalId && statuses.Contains(r.RequestStatus), ct);
 
    public async Task<bool> UserExistsAsync(int userId, CancellationToken ct = default) =>
        await _context.Set<User>().AnyAsync(u => u.Id == userId && u.DeletedAt == null, ct);
 
    public async Task<Animal?> GetAnimalAsync(int animalId, CancellationToken ct = default) =>
        await _context.Set<Animal>().AsNoTracking().FirstOrDefaultAsync(a => a.Id == animalId, ct);
 
    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
 
    private static IQueryable<AdoptionRequest> WithDetails(IQueryable<AdoptionRequest> query) =>
        query.Include(r => r.Animal).Include(r => r.Adoption);
}