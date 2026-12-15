using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces;
using Shelter_Hervas.Domain.Entities.Interfaces.Managers;
using Shelter_Hervas.Infrastructure.Identity;

namespace Shelter_Hervas.Infrastructure.Managers
{
    public class AccountIdentityManager : IAccountManager<int>
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;

        public AccountIdentityManager(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            RoleManager<IdentityRole<int>> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // Vyhledá uživatele podle zadaných údajů (email) a nastaví jej jako aktuálně přihlášeného uživatele.
        public async Task<IUser<int>?> Login(string email, string password, bool rememberMe = false)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return null;

            var user = await _userManager.FindByEmailAsync(email.Trim());
            if (user is null)
                return null;

            var result = await _signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: true);
            if (!result.Succeeded) return null;

            await LoadRole(user);
            return user;
        }
        // Zaregistruje nového uživatele, kontroluje shodu zadaných hesel a ověřuje, zda e-mail již není použit. a dá mu roli "User"
        public async Task<bool> Register(string username, string email, string password, string passwordConfirmation)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) || password != passwordConfirmation)
                return false;

            if (await _userManager.FindByEmailAsync(email.Trim()) is not null)
                return false;

            var user = new User
            {
                UserName = username.Trim(),
                Email = email.Trim()
            };

            // Identity (IPasswordHasher<User>) + sůl
            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                return false;

            if (!await SetSingleRole(user, RoleEnum.User))
            {
                await _userManager.DeleteAsync(user); // vrat nedodelany ucet
                return false;
            }
            return true;
        }
        //Logout
        public Task Logout() => _signInManager.SignOutAsync();

        // GetCurrentUser       UpdateUsername
        // DeleteUserAccount    UpdateUserRole      GetUsers
        
        //GetCurrentUser = Vrátí údaje aktuálně přihlášeného uživatele.
        public async Task<IUser<int>?> GetCurrentUser(ClaimsPrincipal principal)
        {
            if (principal?.Identity?.IsAuthenticated != true)
                return null;

            var user = await _userManager.GetUserAsync(principal);
            if (user is null)
                return null;

            await LoadRole(user);
            return user;
        }
        //UpdateUsername = Aktualizuje údaje uživatelského profilu, konkrétně jméno uživatele.
        public async Task<bool> UpdateUsername(int userId, string newUsername)
        {
            if (string.IsNullOrWhiteSpace(newUsername))
                return false;

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user is null || user.IsDeleted)
                return false;

            var result = await _userManager.SetUserNameAsync(user, newUsername.Trim());
            return result.Succeeded;
        }
        //DeleteUserAccount = Bezpečně odstraní účet aktuálního uživatele.
        public async Task<bool> DeleteUserAccount(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user is null || user.IsDeleted)
                return false;

            // Osetreni, aby nebyl perma vymazan admin
            if (await _userManager.IsInRoleAsync(user, RoleEnum.Admin.ToString()))
            {
                var admins = await _userManager.GetUsersInRoleAsync(RoleEnum.Admin.ToString());
                if (admins.Count <= 1)
                    return false;
            }
            // Osobni udaje pryc. Radek uzivatele zustava, takze dary, zadosti a zpravy drzi vazbu na UserId.
            user.UserName = $"deleted_{user.Id}";
            user.Email = $"deleted_{user.Id}@deleted.invalid";
            user.PhoneNumber = null;
            user.PasswordHash = null;                       // nelze se prihlasit heslem
            user.EmailConfirmed = false;
            user.PhoneNumberConfirmed = false;
            user.TwoFactorEnabled = false;
            user.LockoutEnabled = true;
            user.LockoutEnd = DateTimeOffset.MaxValue;      // trvale zamceno
            user.DeletedAt = DateTime.UtcNow;
 
            var updated = await _userManager.UpdateAsync(user);
            if (!updated.Succeeded)
                return false;
 
            // Ucet je uz nepouzitelny, zbytek uklidu je best-effort: role, externi prihlaseni, claimy.
            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Count > 0)
                await _userManager.RemoveFromRolesAsync(user, roles);
 
            foreach (var login in await _userManager.GetLoginsAsync(user))
                await _userManager.RemoveLoginAsync(user, login.LoginProvider, login.ProviderKey);
 
            var claims = await _userManager.GetClaimsAsync(user);
            if (claims.Count > 0)
                await _userManager.RemoveClaimsAsync(user, claims);
 
            // Zneplatni cookies, ktere uz byly vydane.
            await _userManager.UpdateSecurityStampAsync(user);
            return true;
        }
        
        //UpdateUserRole = Změní roli vybraného uživatele.
        public async Task<bool> UpdateUserRole(int userId, string newRole)
        {
            if (!Enum.TryParse<RoleEnum>(newRole, true, out var role))
                return false;

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user is null || user.IsDeleted)
                return false;

            return await SetSingleRole(user, role);
        }
        //GetUsers = Zpřístupní seznam uživatelů pro správu v administraci.
        public async Task<IList<IUser<int>>> GetUsers()
        {
            var users = await _userManager.Users.AsNoTracking().ToListAsync();
            foreach (var user in users)
                await LoadRole(user);

            return users.Cast<IUser<int>>().ToList();
        }
/////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //LoadRole = Nacte current roli
        private async Task LoadRole(User user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            user.Role = roles
                .Select(r => Enum.TryParse<RoleEnum>(r, true, out var parsed) ? parsed : (RoleEnum?)null)
                .FirstOrDefault(r => r.HasValue) ?? RoleEnum.User;
        }

        //SetSingleRole = Kontrola existence a setnutí jedné role
        private async Task<bool> SetSingleRole(User user, RoleEnum role)
        {
            var roleName = role.ToString();

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                var created = await _roleManager.CreateAsync(new IdentityRole<int>(roleName));
                if (!created.Succeeded)
                    return false;
            }

            var current = await _userManager.GetRolesAsync(user);
            if (current.Count > 0)
            {
                var removed = await _userManager.RemoveFromRolesAsync(user, current);
                if (!removed.Succeeded)
                    return false;
            }
            var added = await _userManager.AddToRoleAsync(user, roleName);
            return added.Succeeded;
        }
    }
}