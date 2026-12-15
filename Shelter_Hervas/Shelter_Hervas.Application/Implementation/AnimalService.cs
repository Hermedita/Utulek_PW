using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class AnimalService : IAnimalService
{
    private const int MaxNameLength = 100;
    private const int MaxTypeLength = 50;
    private const int MaxAge = 150;        // [Range(0,150)]
 
    private readonly IAnimalRepository _animalRepository;
 
    public AnimalService(IAnimalRepository animalRepository)
    {
        _animalRepository = animalRepository;
    }
    
    // GetAllAnimals	Zpřístupní seznam zvířat a výchozí data.
    public Task<IReadOnlyList<Animal>> GetAllAnimals(CancellationToken ct = default) =>
        _animalRepository.GetAllAsync(ct);
 
    // GetAnimalById	Načte údaje o vybraném zvířeti podle jeho ID.
    public Task<Animal?> GetAnimalById(int animalId, CancellationToken ct = default) =>
        _animalRepository.GetByIdAsync(animalId, ct);
 
    // CreateAnimal	Vytvoří Animal
    public async Task<Animal?> CreateAnimal(CreateAnimalRequest request, CancellationToken ct = default)
    {
        if (!await IsValid(request.Name, request.Type, request.Age, request.Gender,
                request.SpeciesId, request.BreedId, ct))
        {
            return null;
        }
 
        var animal = new Animal
        {
            Name = Clean(request.Name),
            Type = Clean(request.Type),
            Age = request.Age,
            Gender = request.Gender,
            SpeciesId = request.SpeciesId,
            BreedId = request.BreedId,
            Adoptable = request.Adoptable
        };
 
        await _animalRepository.AddAsync(animal, ct);
        await _animalRepository.SaveChangesAsync(ct);
        return animal;
    }
    
    // UpdateAnimalAdoptable	Změna stavu bool(Y/N) adoptable animal.
    public async Task<bool> UpdateAnimalAdoptable(int animalId, bool adoptable, CancellationToken ct = default)
    {
        var animal = await _animalRepository.GetByIdAsync(animalId, ct);
        if (animal is null)
        {
            return false;
        }
 
        animal.Adoptable = adoptable;
        _animalRepository.Update(animal);
        await _animalRepository.SaveChangesAsync(ct);
        return true;
    }
    
    // UpdateAnimal	Upraví jakékoliv údaje o zvířeti.
    public async Task<bool> UpdateAnimal(UpdateAnimalRequest request, CancellationToken ct = default)
    {
        var animal = await _animalRepository.GetByIdAsync(request.Id, ct);
        if (animal is null ||
            !await IsValid(request.Name, request.Type, request.Age, request.Gender,
                request.SpeciesId, request.BreedId, ct))
        {
            return false;
        }
 
        animal.Name = Clean(request.Name);
        animal.Type = Clean(request.Type);
        animal.Age = request.Age;
        animal.Gender = request.Gender;
        animal.SpeciesId = request.SpeciesId;
        animal.BreedId = request.BreedId;
        animal.Adoptable = request.Adoptable;
 
        _animalRepository.Update(animal);
        await _animalRepository.SaveChangesAsync(ct);
        return true;
    }
 
    // FilterByGenders	Vrátí animallisting filtrovaný po parametru „pohlaví“
    public Task<IReadOnlyList<AnimalListing>> FilterByGenders(GenderEnum gender, bool onlyActive = false, CancellationToken ct = default) =>
        _animalRepository.GetListingsByGenderAsync(gender, onlyActive, ct);
 
    // kontrola vsech pravidel
    private async Task<bool> IsValid(
        string? name, string? type, int? age, GenderEnum? gender, int speciesId, int? breedId, CancellationToken ct)
    {
        if (name?.Trim().Length > MaxNameLength || type?.Trim().Length > MaxTypeLength){return false;}
        if (age is < 0 or > MaxAge){return false;}
        if (gender.HasValue && !Enum.IsDefined(gender.Value)){return false;}
        if (!await _animalRepository.SpeciesExistsAsync(speciesId, ct)){return false;}
        return breedId is null || await _animalRepository.BreedBelongsToSpeciesAsync(breedId.Value, speciesId, ct);
    }
    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
