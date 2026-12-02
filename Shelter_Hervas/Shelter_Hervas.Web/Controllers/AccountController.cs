using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;

namespace Shelter_Hervas.Web.Controllers;

public class AccountController : Controller
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _accountService.Login(request.Email, request.Password);
        if (user is null)
        {
            return Unauthorized(new { message = "Neplatný e-mail nebo heslo." });
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.LoginName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));

        return Ok(new { id = user.Id, name = user.LoginName, email = user.Email, role = user.Role.ToString() });
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var registered = await _accountService.Register(
            request.Username, request.Email, request.Password, request.PasswordConfirmation);

        return registered
            ? Ok(new { message = "Registrace proběhla úspěšně." })
            : BadRequest(new { message = "Registrace se nezdařila. Zkontrolujte údaje a dostupnost e-mailu." });
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _accountService.Logout();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }

    public sealed record LoginRequest(string Email, string Password);
    public sealed record RegisterRequest(string Username, string Email, string Password, string PasswordConfirmation);
}