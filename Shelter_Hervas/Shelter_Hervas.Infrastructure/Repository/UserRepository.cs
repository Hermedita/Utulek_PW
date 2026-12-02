using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;
using Shelter_Hervas.Infrastructure.Database;

namespace Shelter_Hervas.Infrastructure.Repository;

public class UserRepository : IUserRepository
{
    private readonly ShelterDbContext _context;

    public UserRepository(ShelterDbContext context)
    {
        _context = context;
    }

    public Task<User?> GetByEmail(string email)
    {
        return _context.Users.SingleOrDefaultAsync(user => user.Email == email);
    }

    public Task<User?> GetById(int userId)
    {
        return _context.Users.SingleOrDefaultAsync(user => user.Id == userId);
    }

    public Task<User?> GetCurrentUser(ClaimsPrincipal claimsPrincipal)
    {
        var userId = claimsPrincipal.Claims
            .FirstOrDefault(claim => claim.Type == ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userId, out var id) ? GetById(id) : Task.FromResult<User?>(null);
    }

    public async Task<IList<User>> GetUsers()
    {
        return await _context.Users.AsNoTracking().OrderBy(user => user.Id).ToListAsync();
    }

    public async Task Add(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> Update(User user)
    {
        _context.Users.Update(user);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> Delete(User user)
    {
        _context.Users.Remove(user);
        return await _context.SaveChangesAsync() > 0;
    }
}
