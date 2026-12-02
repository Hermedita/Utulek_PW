using Shelter_Hervas.Domain.Entities.Interfaces;

namespace Shelter_Hervas.Application.Abstraction;

public interface IAccountService
{
    Task<IUser<int>?> Login(string email, string password);
    Task<bool> Register(string username, string email, string password, string passwordConfirmation);
    Task Logout();
}
