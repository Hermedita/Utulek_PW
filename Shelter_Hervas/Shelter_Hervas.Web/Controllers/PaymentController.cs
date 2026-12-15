using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Web.Controllers;

public class PaymentController : Controller
{
    //Payment
        //CreatePayment
        //UpdatePaymentStatus
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePayment(CreatePaymentRequest request, CancellationToken ct = default)
        {
            var payment = await _paymentService.CreatePayment(request, ct);
            if (payment is null)
                return BadRequest("Platbu se nepodařilo vytvořit. Zkontrolujte platební metodu a částku.");

            return Ok(ToDto(payment));
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePaymentStatus(int paymentId, PaymentStatus status, CancellationToken ct = default)
        {
            var updated = await _paymentService.UpdatePaymentStatus(paymentId, status, ct);
            return updated ? Ok() : BadRequest("Stav platby se nepodařilo aktualizovat.");
        }

        // Adjust property names to match your Payment entity.
        private static object ToDto(Payment payment) => new
        {
            payment.Id,
            payment.PayMethod,
            payment.PayDate,
            payment.Price,
            PaymentStatus = payment.PaymentStatus.ToString(),
            payment.Refund
        };
}