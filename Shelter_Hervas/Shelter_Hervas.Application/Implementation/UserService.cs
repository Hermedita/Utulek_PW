using System.Security.Claims;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities.Interfaces;
using Shelter_Hervas.Domain.Entities.Interfaces.Managers;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class UserService : IUserService
{
    private readonly IAccountManager<int> _accountManager;

    public UserService(IAccountManager<int> accountManager)
    {
        _accountManager = accountManager;
    }

    public Task<IUser<int>?> GetCurrentUser(ClaimsPrincipal claimsPrincipal) =>
        _accountManager.GetCurrentUser(claimsPrincipal);

    public Task<bool> UpdateUsername(int userId, string newUsername) =>
        _accountManager.UpdateUsername(userId, newUsername);

    public Task<bool> DeleteUserAccount(int userId) =>
        _accountManager.DeleteUserAccount(userId);

    public Task<bool> UpdateUserRole(int userId, string newRole) =>
        _accountManager.UpdateUserRole(userId, newRole);

    public Task<IList<IUser<int>>> GetUsers() =>
        _accountManager.GetUsers();
}