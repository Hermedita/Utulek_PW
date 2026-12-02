using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class AnimalService : IAnimalService
{
    private readonly IAnimalRepository _repository;

    public AnimalService(IAnimalRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Animal>> GetAll() => _repository.GetAllAsync();

    public Task<Animal?> GetById(int id) => _repository.GetByIdAsync(id);

    public async Task<Animal> Add(Animal animal)
    {
        await _repository.AddAsync(animal);
        await _repository.SaveChangesAsync();
        return animal;
    }

    public async Task<bool> Update(Animal animal)
    {
        var existing = await _repository.GetByIdAsync(animal.Id);
        if (existing is null)
        {
            return false;
        }

        existing.Name = animal.Name;
        existing.Type = animal.Type;
        existing.Age = animal.Age;
        existing.Gender = animal.Gender;
        existing.SpeciesId = animal.SpeciesId;
        existing.BreedId = animal.BreedId;
        existing.Adoptable = animal.Adoptable;
        existing.Image = animal.Image;
        existing.Intro = animal.Intro;
        existing.Description = animal.Description;
        existing.Care = animal.Care;
        existing.Location = animal.Location;

        await _repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var animal = await _repository.GetByIdAsync(id);
        if (animal is null)
        {
            return false;
        }

        await _repository.RemoveRelatedDataAsync(id);
        _repository.Remove(animal);
        await _repository.SaveChangesAsync();
        return true;
    }
}
