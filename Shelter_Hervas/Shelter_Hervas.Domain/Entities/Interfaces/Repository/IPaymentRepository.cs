using Shelter_Hervas.Domain.Entities.Interfaces;

namespace Shelter_Hervas.Domain.Entities.Interfaces.Repository;

public interface IPaymentRepository : IRepository<Payment,  int>
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}