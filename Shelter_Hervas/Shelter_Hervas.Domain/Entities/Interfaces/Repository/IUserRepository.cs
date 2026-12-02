using System.Security.Claims;
using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Domain.Entities.Interfaces.Repository;

public interface IUserRepository
{
    Task<User?> GetByEmail(string email);
    Task<User?> GetById(int userId);
    Task<User?> GetCurrentUser(ClaimsPrincipal claimsPrincipal);
    Task<IList<User>> GetUsers();
    Task Add(User user);
    Task<bool> Update(User user);
    Task<bool> Delete(User user);
}