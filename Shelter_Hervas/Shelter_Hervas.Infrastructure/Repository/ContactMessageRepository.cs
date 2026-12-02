using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;
using Shelter_Hervas.Infrastructure.Database;

namespace Shelter_Hervas.Infrastructure.Repository;

public class ContactMessageRepository : IContactMessageRepository
{
    private readonly ShelterDbContext _context;

    public ContactMessageRepository(ShelterDbContext context)
    {
        _context = context;
    }

    public async Task Add(ContactMessage message)
    {
        await _context.ContactMessages.AddAsync(message);
        await _context.SaveChangesAsync();
    }

    public async Task<IList<ContactMessage>> GetAll()
    {
        return await _context.ContactMessages
            .AsNoTracking()
            .OrderByDescending(message => message.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> Delete(int id)
    {
        var message = await _context.ContactMessages.FindAsync(id);
        if (message is null)
        {
            return false;
        }

        _context.ContactMessages.Remove(message);
        return await _context.SaveChangesAsync() > 0;
    }
}
