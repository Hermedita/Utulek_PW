using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class AccountService : IAccountService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public AccountService(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<IUser<int>?> Login(string email, string password)
    {
        var user = await _userRepository.GetByEmail(email.Trim().ToLowerInvariant());
        if (user is null || !_passwordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
        {
            return null;
        }

        return user;
    }

    public async Task<bool> Register(string username, string email, string password, string passwordConfirmation)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) || password != passwordConfirmation)
        {
            return false;
        }

        var normalizedEmail = email.Trim().ToLowerInvariant();
        if (await _userRepository.GetByEmail(normalizedEmail) is not null)
        {
            return false;
        }

        var (hash, salt) = _passwordHasher.Hash(password);
        await _userRepository.Add(new User
        {
            LoginName = username.Trim(),
            Email = normalizedEmail,
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = RoleEnum.User
        });

        return true;
    }

    public Task Logout()
    {
        return Task.CompletedTask;
    }
}
