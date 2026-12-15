using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;
using Shelter_Hervas.Infrastructure.Database;

namespace Shelter_Hervas.Infrastructure.Repository;
using Shelter_Hervas.Infrastructure.Identity;

public class DonationRepository : IDonationRepository
{
    private readonly ShelterDbContext _context;
    private readonly DbSet<Donation> _donations;
    public DonationRepository(ShelterDbContext context)
    {
        _context = context;
        _donations = _context.Donations;
    }
    public async Task<Donation?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _donations.Include(d => d.Payment).FirstOrDefaultAsync(d => d.Id == id, ct);
 
    public async Task<IReadOnlyList<Donation>> GetAllAsync(CancellationToken ct = default) =>
        await _donations.AsNoTracking()
            .Include(d => d.Payment)
            .OrderByDescending(d => d.Payment.PayDate)
            .ToListAsync(ct);
 
    public async Task<IReadOnlyList<Donation>> FindAsync(Expression<Func<Donation, bool>> predicate, CancellationToken ct = default) =>
        await _donations.AsNoTracking()
            .Include(d => d.Payment)
            .Where(predicate)
            .OrderByDescending(d => d.Payment.PayDate)
            .ToListAsync(ct);
 
    public async Task AddAsync(Donation entity, CancellationToken ct = default) =>
        await _donations.AddAsync(entity, ct);
 
    public void Update(Donation entity) => _donations.Update(entity);
 
    public void Remove(Donation entity) => _donations.Remove(entity);
 
    public async Task<IReadOnlyList<Donation>> GetByUserIdAsync(int userId, CancellationToken ct = default) =>
        await FindAsync(d => d.UserId == userId, ct);
 
    public async Task<bool> UserExistsAsync(int userId, CancellationToken ct = default) =>
        await _context.Set<User>().AnyAsync(u => u.Id == userId, ct);
 
    public async Task<Payment?> GetPaymentAsync(int paymentId, CancellationToken ct = default) =>
        await _context.Set<Payment>().AsNoTracking().FirstOrDefaultAsync(p => p.Id == paymentId, ct);
 
    public async Task<bool> PaymentHasDonationAsync(int paymentId, CancellationToken ct = default) =>
        await _donations.AnyAsync(d => d.PaymentId == paymentId, ct);
 
    public async Task<bool> TrySaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            await _context.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            return false;
        }
    }
}