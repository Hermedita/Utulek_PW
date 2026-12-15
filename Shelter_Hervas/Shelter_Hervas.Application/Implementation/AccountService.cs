using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities.Interfaces;
using Shelter_Hervas.Domain.Entities.Interfaces.Managers;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class AccountService : IAccountService
{
    private readonly IAccountManager<int> _accountManager;

    public AccountService(IAccountManager<int> accountManager)
    {
        _accountManager = accountManager;
    }

    public Task<IUser<int>?> Login(string email, string password) => _accountManager.Login(email, password);

    public Task<bool> Register(string username, string email, string password, string passwordConfirmation) =>
        _accountManager.Register(username, email, password, passwordConfirmation);

    public Task Logout() => _accountManager.Logout();
}