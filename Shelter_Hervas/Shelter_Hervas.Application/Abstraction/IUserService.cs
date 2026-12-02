using System.Security.Claims;
using Shelter_Hervas.Domain.Entities.Interfaces;

namespace Shelter_Hervas.Application.Abstraction;

public interface IUserService
{
    Task<IUser<int>?> GetCurrentUser(ClaimsPrincipal claimsPrincipal);
    Task<bool> UpdateUsername(int userId, string newUsername);
    Task<bool> DeleteUserAccount(int userId);
    Task<bool> UpdateUserRole(int userId, string newRole);
    Task<IList<IUser<int>>> GetUsers();
}
