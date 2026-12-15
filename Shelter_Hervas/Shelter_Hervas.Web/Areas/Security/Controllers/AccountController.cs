using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Infrastructure.Identity;


namespace Shelter_Hervas.Web.Areas.Security.Controllers;

[Area("Security")]
[Authorize]
public class AccountController : Controller
{
    private readonly IUserService _userService;
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService,  IUserService userService)
    {
        _accountService = accountService;
        _userService = userService;
    }
    //iuser
        
    //iaccount
        //login
        //register
        //logout
    
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Login(string email,string password)
    {
        var user = await _accountService.Login(email, password);
        if (user is null)
        {
            ModelState.AddModelError("", "Neplatný e-mail nebo heslo.");
            return View();
        }
        return RedirectToAction("Index", "Home", new { area = "" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Register(
        string username,
        string email,
        string password,
        string passwordConfirmation)
    {
        var registered = await _accountService.Register(
            username,
            email,
            password,
            passwordConfirmation);
        
        if (!registered)
        {
            ModelState.AddModelError("","Registrace se nezdařila. Zkontrolujte údaje a dostupnost e-mailu.");
            return View("Login");
        }
        return RedirectToAction("Login");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _accountService.Logout();
        return RedirectToAction("Index", "Home", new { area = "" });
    }
}
    
