namespace Shelter_Hervas.Domain.Entities.Interfaces.Repository;

public interface IDonationRepository : IRepository<Donation, int>
{
    Task<IReadOnlyList<Donation>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<bool> UserExistsAsync(int userId, CancellationToken ct = default);
    Task<Payment?> GetPaymentAsync(int paymentId, CancellationToken ct = default);
    Task<bool> PaymentHasDonationAsync(int paymentId, CancellationToken ct = default);
    Task<bool> TrySaveChangesAsync(CancellationToken ct = default);
}