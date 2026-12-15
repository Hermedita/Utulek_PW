using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Infrastructure.Identity;

namespace Shelter_Hervas.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly IUserService _userService;

    public ProfileController(IUserService userService)
    {
        _userService = userService;
    }

    public IActionResult Index()
    {
        return View();
    }
    // [HttpPost]
    // [ValidateAntiForgeryToken]
    // public async Task<IActionResult> Logout()
    // {
    //     await HttpContext.SignOutAsync(
    //         CookieAuthenticationDefaults.AuthenticationScheme
    //     );
    //
    //     return RedirectToAction("Index", "Home");
    // }
    
    
    // [HttpGet]
    // public async Task<IActionResult> GetCurrentUser()
    // {
    //     var user = await _userService.GetCurrentUser(User);
    //     return user is null ? Unauthorized() : Ok(new { id = user.Id, name = user.UserName, email = user.Email, role = user.Role.ToString() });
    // }
    //
    // [HttpPost]
    // public async Task<IActionResult> UpdateUsername(string newUsername)
    // {
    //     if (string.IsNullOrWhiteSpace(newUsername))
    //         return BadRequest("Jméno nesmí být prázdné.");
    //
    //     var current = await _userService.GetCurrentUser(User);
    //     if (current is null)
    //         return Unauthorized();
    //
    //     var updated = await _userService.UpdateUsername(current.Id, newUsername.Trim());
    //     return updated ? Ok() : BadRequest("Jméno se nepodařilo změnit.");
    //
    // }
    //
    // [HttpDelete]
    // public async Task<IActionResult> DeleteUserAccount()
    // {
    //     if (!int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var userId) ||
    //         !await _userService.DeleteUserAccount(userId))
    //     {
    //         return BadRequest();
    //     }
    //
    //     await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    //     return Ok();
    // }
    //
    // [Authorize(Roles = "Admin")]
    // [HttpGet]
    // public async Task<IActionResult> GetUsers()
    // {
    //     var users = await _userService.GetUsers();
    //     return Ok(users.Select(user => new
    //     {
    //         id = user.Id,
    //         name = user.UserName,
    //         email = user.Email,
    //         role = user.Role.ToString()
    //     }));
    // }
    //
    // [Authorize(Roles = "Admin")]
    // [HttpPost]
    // public async Task<IActionResult> UpdateUserRole([FromBody] UpdateUserRoleRequest request)
    // {
    //     return await _userService.UpdateUserRole(request.UserId, request.Role) ? Ok() : BadRequest();
    // }
    //
    // public sealed record UpdateUsernameRequest(string Username);
    // public sealed record UpdateUserRoleRequest(int UserId, string Role);
}