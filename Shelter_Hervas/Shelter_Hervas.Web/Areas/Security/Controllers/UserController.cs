namespace Shelter_Hervas.Web.Areas.Security.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities.Interfaces.Managers;
using Shelter_Hervas.Infrastructure.Identity;

[Area("Security")]
[Authorize]
public class UserController : Controller
{
    private const string AdminRole = "Admin";

    private readonly IUserService _userService;
    private readonly IAccountManager<int> _accountManager;

    public UserController(IUserService userService, IAccountManager<int> accountManager)
    {
        _userService = userService;
        _accountManager = accountManager;
    }

    // Any logged-in user: data of the current user (profile name, email, role badge).
    [HttpGet]
    public async Task<IActionResult> GetCurrentUser()
    {
        var user = await _userService.GetCurrentUser(User);
        if (user is null)
            return Unauthorized();

        // Projection only: never send the whole Identity user (password hash, security stamp...) to the browser.
        return Ok(new { user.Id, user.UserName, user.Email, Role = user.Role.ToString() });
    }

    // Any logged-in user, but only for their own account.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUsername(string newUsername)
    {
        if (string.IsNullOrWhiteSpace(newUsername))
            return BadRequest("Jméno nesmí být prázdné.");

        var current = await _userService.GetCurrentUser(User);
        if (current is null)
            return Unauthorized();

        var updated = await _userService.UpdateUsername(current.Id, newUsername.Trim());
        return updated ? Ok() : BadRequest("Jméno se nepodařilo změnit.");
    }

    // Owner of the account or admin.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUserAccount(int userId)
    {
        var current = await _userService.GetCurrentUser(User);
        if (current is null)
            return Unauthorized();

        var isOwner = current.Id == userId;
        if (!isOwner && !User.IsInRole(AdminRole))
            return Forbid();

        var deleted = await _userService.DeleteUserAccount(userId);
        if (!deleted)
            return BadRequest("Účet se nepodařilo smazat (neexistuje, je už smazaný, nebo jde o posledního administrátora).");

        // Deleting your own account: end the session right away instead of waiting for the security stamp check.
        if (isOwner)
            await _accountManager.Logout();

        return Ok();
    }

    // Admin only.
    [HttpPost]
    [Authorize(Roles = AdminRole)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUserRole(int userId, string newRole)
    {
        if (string.IsNullOrWhiteSpace(newRole))
            return BadRequest("Role nesmí být prázdná.");

        var updated = await _userService.UpdateUserRole(userId, newRole);
        return updated ? Ok() : BadRequest("Roli se nepodařilo změnit (neznámá role nebo uživatel neexistuje).");
    }

    // Admin only.
    [HttpGet]
    [Authorize(Roles = AdminRole)]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _userService.GetUsers();

        // Soft-deleted accounts stay in the table (renamed to deleted_<id>), so hide them from the admin list.
        return Ok(users
            .Where(u => u is not User { IsDeleted: true })
            .Select(u => new { u.Id, u.UserName, u.Email, Role = u.Role.ToString() }));
    }
}