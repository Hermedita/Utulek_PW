using System.Security.Claims;

namespace Shelter_Hervas.Domain.Entities.Interfaces.Managers
{
    public interface IAccountManager<TKey> where TKey : notnull
    {
        Task<IUser<TKey>?> Login(string email, string password, bool rememberMe = false);
        Task<bool> Register(string username, string email, string password, string passwordConfirmation);
        Task Logout();
        //user
        Task<IUser<TKey>?> GetCurrentUser(ClaimsPrincipal principal);
        Task<bool> UpdateUsername(TKey userId, string newUsername);
        Task<bool> DeleteUserAccount(TKey userId);
        Task<bool> UpdateUserRole(TKey userId, string newRole);
        Task<IList<IUser<TKey>>> GetUsers();
    }
}