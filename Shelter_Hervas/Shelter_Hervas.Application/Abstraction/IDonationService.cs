using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Application.Abstraction;

public interface IDonationService
{
    Task<Donation?> CreateDonation(int userId, int paymentId, CancellationToken ct = default);
    Task<IReadOnlyList<Donation>> GetAllDonations(CancellationToken ct = default);
    Task<IReadOnlyList<Donation>> GetDonationsByUser(int userId, CancellationToken ct = default);
}