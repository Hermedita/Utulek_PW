using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;

namespace Shelter_Hervas.Web.Controllers;

public class MessageController : Controller
{
    private readonly IMessageService _messageService;

    public MessageController(IMessageService messageService)
    {
        _messageService = messageService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateContactMessage([FromBody] CreateContactMessageRequest request)
    {
        var created = await _messageService.CreateContactMessage(request.Name, request.Email, request.Text);
        return created
            ? Ok(new { message = "Zpráva byla odeslána." })
            : BadRequest(new { message = "Zprávu se nepodařilo uložit." });
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpGet]
    public async Task<IActionResult> GetContactMessages()
    {
        var messages = await _messageService.GetContactMessages();
        return Ok(messages.Select(message => new
        {
            id = message.Id,
            name = message.Name,
            email = message.Email,
            text = message.Text,
            date = message.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd")
        }));
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpDelete]
    public async Task<IActionResult> DeleteContactMessage(int id)
    {
        return await _messageService.DeleteContactMessage(id) ? Ok() : NotFound();
    }

    public sealed record CreateContactMessageRequest(string Name, string Email, string Text);
}
