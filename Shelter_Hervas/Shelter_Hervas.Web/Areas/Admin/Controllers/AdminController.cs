using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities.Interfaces;
using Shelter_Hervas.Infrastructure.Identity;

namespace Shelter_Hervas.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IUserService _userService;

    public AdminController(IUserService userService)
    {
        _userService = userService;
    }
                                    //iUser
    [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUserAccount(int userId)
        {
            var deleted = await _userService.DeleteUserAccount(userId);
            if (!deleted)
                return BadRequest("Účet se nepodařilo smazat.");

            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserRole(int userId, string newRole)
        {
            if (string.IsNullOrWhiteSpace(newRole))
                return BadRequest("Role nesmí být prázdná.");

            var updated = await _userService.UpdateUserRole(userId, newRole);
            return updated ? Ok() : BadRequest("Roli se nepodařilo změnit.");
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetUsers();
            return Ok(users
                .Where(u => u is not User { IsDeleted: true })
                .Select(user => new
                {
                    id = user.Id,
                    name = user.UserName,
                    email = user.Email,
                    role = user.Role.ToString()
                }));
    }
            
    //ISpecies --- same as manager
    //IPayment --- same as manager
    //IMessage --- same as manager
    //ILocation --- same as manager
    //IDonation --- same as manager
    //IBreed --- same as manager
    //IAnimal --- same as manager
    //IAnimalListing --- same as manager
    //IAdoption --- same as manager
    //IAdoptionRequest --- same as manager
    //IAccount --- same as manager
}
