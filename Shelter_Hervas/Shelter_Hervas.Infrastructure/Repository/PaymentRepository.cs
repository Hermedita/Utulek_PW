using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;
using Shelter_Hervas.Infrastructure.Database;

namespace Shelter_Hervas.Infrastructure.Repository;

public class PaymentRepository : IPaymentRepository
{
    private readonly ShelterDbContext _context;
    private readonly DbSet<Payment> _payments;
    
    public PaymentRepository(ShelterDbContext context)
    {
        _context = context;
        _payments = _context.Payments;
    }
    
    public async Task<Payment?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _payments.FirstOrDefaultAsync(p => p.Id == id, ct);
 
    public async Task<IReadOnlyList<Payment>> GetAllAsync(CancellationToken ct = default) =>
        await _payments.AsNoTracking().OrderByDescending(p => p.PayDate).ToListAsync(ct);
 
    public async Task<IReadOnlyList<Payment>> FindAsync(Expression<Func<Payment, bool>> predicate, CancellationToken ct = default) =>
        await _payments.AsNoTracking().Where(predicate).OrderByDescending(p => p.PayDate).ToListAsync(ct);
 
    public async Task AddAsync(Payment entity, CancellationToken ct = default) =>
        await _payments.AddAsync(entity, ct);
 
    public void Update(Payment entity) => _payments.Update(entity);
 
    public void Remove(Payment entity) => _payments.Remove(entity);
 
    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}