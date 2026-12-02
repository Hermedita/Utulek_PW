using System.Security.Claims;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IUser<int>?> GetCurrentUser(ClaimsPrincipal claimsPrincipal)
    {
        return await _userRepository.GetCurrentUser(claimsPrincipal);
    }

    public async Task<bool> UpdateUsername(int userId, string newUsername)
    {
        if (string.IsNullOrWhiteSpace(newUsername))
        {
            return false;
        }

        var user = await _userRepository.GetById(userId);
        if (user is null)
        {
            return false;
        }

        user.LoginName = newUsername.Trim();
        return await _userRepository.Update(user);
    }

    public async Task<bool> DeleteUserAccount(int userId)
    {
        var user = await _userRepository.GetById(userId);
        return user is not null && await _userRepository.Delete(user);
    }

    public async Task<bool> UpdateUserRole(int userId, string newRole)
    {
        if (!Enum.TryParse<RoleEnum>(newRole, true, out var role))
        {
            return false;
        }

        var user = await _userRepository.GetById(userId);
        if (user is null)
        {
            return false;
        }

        user.Role = role;
        return await _userRepository.Update(user);
    }

    public async Task<IList<IUser<int>>> GetUsers()
    {
        var users = await _userRepository.GetUsers();
        return users.Cast<IUser<int>>().ToList();
    }
}
