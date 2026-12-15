using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;

namespace Shelter_Hervas.Web.Controllers;

public class MessageController : Controller
{
    //ContactMessage
        //CreateContactMessage
        //DeleteContactMessage
        //GetContactMessage
        private readonly IMessageService _messageService;

        public MessageController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateContactMessage(string text, CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();
            if (userId is null)
                return Unauthorized();

            var created = await _messageService.CreateContactMessage(userId.Value, text, ct);
            return created ? Ok() : BadRequest("Zprávu se nepodařilo odeslat. Zkontrolujte text zprávy.");
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetContactMessages(CancellationToken ct = default)
        {
            var messages = await _messageService.GetContactMessages(ct);
            return Ok(messages);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteContactMessage(int id, CancellationToken ct = default)
        {
            var deleted = await _messageService.DeleteContactMessage(id, ct);
            return deleted ? Ok() : NotFound();
        }

        private int? GetCurrentUserId()
        {
            var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(rawId, out var id) ? id : null;
        }
}