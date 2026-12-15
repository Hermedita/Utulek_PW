using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Web.Controllers;

public class AdoptionRequestController : Controller
{
    private readonly IAdoptionRequestService _requestService;

    public AdoptionRequestController(IAdoptionRequestService requestService)
    {
        _requestService = requestService;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAdoptionRequest(int animalId, CancellationToken ct = default)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var created = await _requestService.CreateAdoptionRequest(userId.Value, animalId, ct);
        if (created is null)
            return BadRequest("Žádost o adopci se nepodařilo vytvořit.");

        return Ok(ToDto(created));
    }

    [HttpGet]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> GetAdoptionRequests(CancellationToken ct = default)
    {
        var requests = await _requestService.GetAdoptionRequests(ct);
        return Ok(requests.Select(ToDto));
    }

    [HttpGet]
    public async Task<IActionResult> FilterAdoptionRequestByUser(int? userId = null, CancellationToken ct = default)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null)
            return Unauthorized();

        var targetUserId = userId ?? currentUserId.Value;
        var isPrivileged = User.IsInRole("Manager") || User.IsInRole("Admin");
        if (targetUserId != currentUserId.Value && !isPrivileged)
            return Forbid();

        var requests = await _requestService.FilterAdoptionRequestByUser(targetUserId, ct);
        return Ok(requests.Select(ToDto));
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetExpiredRequestStatuses(int olderThanHours = 24, CancellationToken ct = default)
    {
        if (olderThanHours <= 0)
            return BadRequest("Počet hodin musí být větší než 0.");

        var count = await _requestService.ResetExpiredRequestStatuses(TimeSpan.FromHours(olderThanHours), ct);
        return Ok(new { resetCount = count });
    }

    private int? GetCurrentUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(rawId, out var id) ? id : null;
    }

    private static object ToDto(AdoptionRequest request) => new
    {
        request.Id,
        request.UserId,
        request.AnimalId,
        RequestStatus = request.RequestStatus.ToString(),
        request.RequestStatusChangedAt
    };
    //Iadoptionrequest
        //createadoptionrequest
        ////securecheckadoption
        //resetexpiredrequestStatuses
        //getadoptionrequest
        //filteradoptionrequestbyuser
}