using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Application.Abstraction;

public sealed record CreateAnimalRequest(
    string? Name,
    string? Type,
    int? Age,
    GenderEnum? Gender,
    int SpeciesId,
    int? BreedId,
    bool Adoptable);
 
public sealed record UpdateAnimalRequest(
    int Id,
    string? Name,
    string? Type,
    int? Age,
    GenderEnum? Gender,
    int SpeciesId,
    int? BreedId,
    bool Adoptable);


public interface IAnimalService
{
    // GetAllAnimals	Zpřístupní seznam zvířat a výchozí data.
    Task<IReadOnlyList<Animal>> GetAllAnimals(CancellationToken ct = default);
 
    // GetAnimalById	Načte údaje o vybraném zvířeti podle jeho ID.
    Task<Animal?> GetAnimalById(int animalId, CancellationToken ct = default);
 
    // CreateAnimal	Vytvoří Animal
    Task<Animal?> CreateAnimal(CreateAnimalRequest request, CancellationToken ct = default);
 
    // UpdateAnimalAdoptable	Změna stavu bool(Y/N) adoptable animal.
    Task<bool> UpdateAnimalAdoptable(int animalId, bool adoptable, CancellationToken ct = default);
 
    // UpdateAnimal	Upraví jakékoliv údaje o zvířeti.
    Task<bool> UpdateAnimal(UpdateAnimalRequest request, CancellationToken ct = default);
 
    // FilterByGenders	Vrátí animallisting filtrovaný po parametru „pohlaví“
    Task<IReadOnlyList<AnimalListing>> FilterByGenders(GenderEnum gender, bool onlyActive = false, CancellationToken ct = default);

}
