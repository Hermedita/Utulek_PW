namespace Shelter_Hervas.Application.Abstraction;

public sealed record AnimalCatalogueDTO(
    int ListingId,
    int AnimalId,
    
    string? Name,
    string? Type,
    int? Age,
    
    string? Gender,
    bool Adoptable,
    int? SpeciesId,
    
    string? SpeciesName,
    int? BreedId,
    string? BreedName,
    int? LocationId,
    string? LocationName,
    string? Intro,
    string? Description,
    string? Care,
    string? Image,
    string ListingStatus
);