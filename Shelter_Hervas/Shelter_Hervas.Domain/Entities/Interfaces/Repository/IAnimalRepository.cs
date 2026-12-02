using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Repository;

namespace Shelter_Hervas.Domain.Entities.Interfaces.Repository;

public interface IAnimalRepository : IRepository<Animal, int>
{
    Task SaveChangesAsync(CancellationToken ct = default);
    Task RemoveRelatedDataAsync(int animalId);
}
