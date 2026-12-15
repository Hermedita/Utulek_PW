using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Web.Controllers;

public class DonationController : Controller
{
        private readonly IDonationService _donationService;

        public DonationController(IDonationService donationService)
        {
            _donationService = donationService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDonation(int paymentId, CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();
            if (userId is null)
                return Unauthorized();

            var donation = await _donationService.CreateDonation(userId.Value, paymentId, ct);
            if (donation is null)
                return BadRequest("Dar se nepodařilo vytvořit. Zkontrolujte stav platby.");

            return Ok(ToDto(donation));
        }

        [HttpGet]
        public async Task<IActionResult> GetDonationsByUser(int? userId = null, CancellationToken ct = default)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId is null)
                return Unauthorized();

            var targetUserId = userId ?? currentUserId.Value;
            var isPrivileged = User.IsInRole("Manager") || User.IsInRole("Admin");
            if (targetUserId != currentUserId.Value && !isPrivileged)
                return Forbid();

            var donations = await _donationService.GetDonationsByUser(targetUserId, ct);
            return Ok(donations.Select(ToDto));
        }

        private int? GetCurrentUserId()
        {
            var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(rawId, out var id) ? id : null;
        }

        private static object ToDto(Donation donation) => new
        {
            donation.Id,
            donation.UserId,
            donation.PaymentId,
            Price = donation.Payment?.Price,
            PayDate = donation.Payment?.PayDate,
            PayMethod = donation.Payment?.PayMethod
        };
}