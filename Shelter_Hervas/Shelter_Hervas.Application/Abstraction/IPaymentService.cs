using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Application.Abstraction;

public sealed record CreatePaymentRequest(string PayMethod, decimal Price);

public interface IPaymentService
{
    Task<Payment?> CreatePayment(CreatePaymentRequest request, CancellationToken ct = default);
    Task<bool> UpdatePaymentStatus(int paymentId, PaymentStatus status, CancellationToken ct = default);
}