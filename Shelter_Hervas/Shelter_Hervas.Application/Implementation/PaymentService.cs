using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class PaymentService : IPaymentService
{
    private const int MaxPayMethodLength = 30;
    private const decimal MaxPrice = 9_999_999_999_999_999.99m;
 
    private readonly IPaymentRepository _paymentRepository;
 
    public PaymentService(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }
 
    public async Task<Payment?> CreatePayment(CreatePaymentRequest request, CancellationToken ct = default)
    {
        var payMethod = request.PayMethod?.Trim() ?? string.Empty;
        if (payMethod.Length == 0 || payMethod.Length > MaxPayMethodLength)
        {return null;}
 
        if (request.Price <= 0 || request.Price > MaxPrice || decimal.Round(request.Price, 2) != request.Price)
        {return null;}
 
        var payment = new Payment
        {
            PayMethod = payMethod,
            PayDate = DateTime.UtcNow,
            Price = request.Price,
            PaymentStatus = PaymentStatus.Processing,
            Refund = false
        };
 
        await _paymentRepository.AddAsync(payment, ct);
        await _paymentRepository.SaveChangesAsync(ct);
        return payment;
    }
 
    public async Task<bool> UpdatePaymentStatus(int paymentId, PaymentStatus status, CancellationToken ct = default)
    {
        //Processing -> Success / Processing -> Failure.
        if (status is not (PaymentStatus.Success or PaymentStatus.Failure)){return false;}
 
        var payment = await _paymentRepository.GetByIdAsync(paymentId, ct);
        if (payment is null){return false;}
 
        if (payment.PaymentStatus != PaymentStatus.Processing){return false;}
 
        payment.PaymentStatus = status;
        _paymentRepository.Update(payment);
        await _paymentRepository.SaveChangesAsync(ct);
        return true;
    }
}