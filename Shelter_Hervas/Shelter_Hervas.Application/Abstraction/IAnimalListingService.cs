using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Application.Abstraction;

    public sealed record CreateAnimalListingRequest(
        int AnimalId,
        int? LocationId,
        string? Description,
        string? Image,
        string? Care,
        string? Intro);
 
    public sealed record UpdateAnimalListingRequest(
        int Id,
        int? LocationId,
        string? Description,
        string? Image,
        string? Care,
        string? Intro);

public interface IAnimalListingService
{
        Task<AnimalListing?> CreateAnimalListing(CreateAnimalListingRequest request, CancellationToken ct = default);
        Task<IReadOnlyList<AnimalListing>> GetAnimalListings(bool onlyActive = false, CancellationToken ct = default);
        Task<bool> UpdateAnimalListing(UpdateAnimalListingRequest request, CancellationToken ct = default);
        Task<bool> UpdateListingStatus(int listingId, ListingStatus status, CancellationToken ct = default);
        Task<bool> DeleteAnimalListing(int listingId, CancellationToken ct = default);
        Task<AnimalListing?> GetListingById(int listingId, CancellationToken ct = default);
}