using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Shelter_Hervas.Application.Abstraction;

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

    [HttpGet]
    public async Task<IActionResult> GetCurrentUser()
    {
        var user = await _userService.GetCurrentUser(User);
        return user is null ? Unauthorized() : Ok(new { id = user.Id, name = user.LoginName, email = user.Email, role = user.Role.ToString() });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateUsername([FromBody] UpdateUsernameRequest request)
    {
        if (!int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var userId))
        {
            return Unauthorized();
        }

        return await _userService.UpdateUsername(userId, request.Username) ? Ok() : BadRequest();
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteUserAccount()
    {
        if (!int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var userId) ||
            !await _userService.DeleteUserAccount(userId))
        {
            return BadRequest();
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _userService.GetUsers();
        return Ok(users.Select(user => new
        {
            id = user.Id,
            name = user.LoginName,
            email = user.Email,
            role = user.Role.ToString()
        }));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> UpdateUserRole([FromBody] UpdateUserRoleRequest request)
    {
        return await _userService.UpdateUserRole(request.UserId, request.Role) ? Ok() : BadRequest();
    }

    public sealed record UpdateUsernameRequest(string Username);
    public sealed record UpdateUserRoleRequest(int UserId, string Role);
}