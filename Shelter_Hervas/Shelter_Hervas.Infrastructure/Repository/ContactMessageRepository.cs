using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;
using Shelter_Hervas.Infrastructure.Database;
using Shelter_Hervas.Infrastructure.Identity;

namespace Shelter_Hervas.Infrastructure.Repository;

public class ContactMessageRepository : IContactMessageRepository
{
private readonly ShelterDbContext _context;
    private readonly DbSet<ContactMessage> _messages;
 
    public ContactMessageRepository(ShelterDbContext context)
    {
        _context = context;
        _messages = context.Set<ContactMessage>(); // use context.ContactMessages if your context exposes it
    }
 
    public async Task<ContactMessage?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _messages.FirstOrDefaultAsync(m => m.Id == id, ct);
 
    public async Task<IReadOnlyList<ContactMessage>> GetAllAsync(CancellationToken ct = default) =>
        await _messages.AsNoTracking().OrderByDescending(m => m.CreatedAt).ToListAsync(ct);
 
    public async Task<IReadOnlyList<ContactMessage>> FindAsync(Expression<Func<ContactMessage, bool>> predicate, CancellationToken ct = default) =>
        await _messages.AsNoTracking().Where(predicate).OrderByDescending(m => m.CreatedAt).ToListAsync(ct);
 
    public async Task AddAsync(ContactMessage entity, CancellationToken ct = default) =>
        await _messages.AddAsync(entity, ct);
 
    public void Update(ContactMessage entity) => _messages.Update(entity);
 
    public void Remove(ContactMessage entity) => _messages.Remove(entity);
 
    public async Task<IReadOnlyList<ContactMessageDetail>> GetAllWithSenderAsync(CancellationToken ct = default) =>
        await (from m in _messages.AsNoTracking()
               join u in _context.Set<User>().AsNoTracking() on m.UserId equals u.Id
               orderby m.CreatedAt descending
               select new ContactMessageDetail(
                   m.Id,
                   m.Text,
                   m.CreatedAt,
                   u.Id,
                   u.UserName ?? string.Empty,
                   u.Email ?? string.Empty))
            .ToListAsync(ct);
 
    public async Task<bool> UserExistsAsync(int userId, CancellationToken ct = default) =>
        await _context.Set<User>().AnyAsync(u => u.Id == userId && u.DeletedAt == null, ct);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
