using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Application.Abstraction;

public interface IAnimalService
{
    Task<IReadOnlyList<Animal>> GetAll();
    Task<Animal?> GetById(int id);
    Task<Animal> Add(Animal animal);
    Task<bool> Update(Animal animal);
    Task<bool> Delete(int id);
}
