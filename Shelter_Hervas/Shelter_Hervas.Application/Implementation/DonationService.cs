using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class DonationService : IDonationService
{
    private readonly IDonationRepository _donationRepository;
 
    public DonationService(IDonationRepository donationRepository)
    {
        _donationRepository = donationRepository;
    }
 
    public async Task<Donation?> CreateDonation(int userId, int paymentId, CancellationToken ct = default)
    {
        if (userId <= 0 || paymentId <= 0){return null;}
        if (!await _donationRepository.UserExistsAsync(userId, ct)){return null;}
        var payment = await _donationRepository.GetPaymentAsync(paymentId, ct);
        if (payment is null || payment.PaymentStatus != PaymentStatus.Success || payment.Refund){return null;}
        if (await _donationRepository.PaymentHasDonationAsync(paymentId, ct)){return null;}
 
        var donation = new Donation { UserId = userId, PaymentId = paymentId };
        await _donationRepository.AddAsync(donation, ct);
 
        return await _donationRepository.TrySaveChangesAsync(ct) ? donation : null;
    }
 
    public Task<IReadOnlyList<Donation>> GetAllDonations(CancellationToken ct = default) =>
        _donationRepository.GetAllAsync(ct);
 
    public Task<IReadOnlyList<Donation>> GetDonationsByUser(int userId, CancellationToken ct = default) =>
        _donationRepository.GetByUserIdAsync(userId, ct);
}