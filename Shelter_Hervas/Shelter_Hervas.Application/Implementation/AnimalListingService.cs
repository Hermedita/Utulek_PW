using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class AnimalListingService : IAnimalListingService
{
    private const int MaxDescriptionLength = 1000;
    private const int MaxImageLength = 500;
    private const int MaxIntroLength = 500;
    private const int MaxCareLength = 500;
 
    private readonly IAnimalListingRepository _listingRepository;
 
    public AnimalListingService(IAnimalListingRepository listingRepository)
    {
        _listingRepository = listingRepository;
    }
 
    public async Task<AnimalListing?> CreateAnimalListing(CreateAnimalListingRequest request, CancellationToken ct = default)
    {
        if (!TextIsValid(request.Description, request.Image, request.Care, request.Intro) ||
            !await _listingRepository.AnimalExistsAsync(request.AnimalId, ct) ||
            !await LocationIsValid(request.LocationId, ct))
        {
            return null;
        }
 
        var listing = new AnimalListing
        {
            ListingStatus = ListingStatus.Active,
            AnimalId = request.AnimalId,
            LocationId = request.LocationId,
            Description = Clean(request.Description),
            Image = Clean(request.Image),
            Care = Clean(request.Care),
            Intro = Clean(request.Intro)
        };
 
        await _listingRepository.AddAsync(listing, ct);
        await _listingRepository.SaveChangesAsync(ct);
        return listing;
    }
 
    public Task<IReadOnlyList<AnimalListing>> GetAnimalListings(bool onlyActive = false, CancellationToken ct = default) =>
        _listingRepository.GetAllWithDetailsAsync(onlyActive, ct);
 
    public async Task<bool> UpdateAnimalListing(UpdateAnimalListingRequest request, CancellationToken ct = default)
    {
        if (!TextIsValid(request.Description, request.Image, request.Care, request.Intro) ||
            !await LocationIsValid(request.LocationId, ct))
        {
            return false;
        }
 
        var listing = await _listingRepository.GetByIdAsync(request.Id, ct);
        if (listing is null)
        {
            return false;
        }
 
        listing.LocationId = request.LocationId;
        listing.Description = Clean(request.Description);
        listing.Image = Clean(request.Image);
        listing.Care = Clean(request.Care);
        listing.Intro = Clean(request.Intro);
 
        _listingRepository.Update(listing);
        await _listingRepository.SaveChangesAsync(ct);
        return true;
    }
 
    public async Task<bool> UpdateListingStatus(int listingId, ListingStatus status, CancellationToken ct = default)
    {
        if (!Enum.IsDefined(status))
        {
            return false;
        }
 
        var listing = await _listingRepository.GetByIdAsync(listingId, ct);
        if (listing is null)
        {
            return false;
        }
 
        listing.ListingStatus = status;
        _listingRepository.Update(listing);
        await _listingRepository.SaveChangesAsync(ct);
        return true;
    }
 
    public async Task<bool> DeleteAnimalListing(int listingId, CancellationToken ct = default)
    {
        var listing = await _listingRepository.GetByIdAsync(listingId, ct);
        if (listing is null){return false;}
        _listingRepository.Remove(listing);
        await _listingRepository.SaveChangesAsync(ct);
        return true;
    }
 
    public Task<AnimalListing?> GetListingById(int listingId, CancellationToken ct = default) =>
        _listingRepository.GetByIdWithDetailsAsync(listingId, ct);
 
    private async Task<bool> LocationIsValid(int? locationId, CancellationToken ct) =>
        locationId is null || await _listingRepository.LocationExistsAsync(locationId.Value, ct);
 
    private static bool TextIsValid(string? description, string? image, string? care, string? intro) =>
        Fits(description, MaxDescriptionLength) &&
        Fits(image, MaxImageLength) &&
        Fits(care, MaxCareLength) &&
        Fits(intro, MaxIntroLength);
 
    private static bool Fits(string? value, int max) => (value?.Trim().Length ?? 0) <= max;
 
    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    
    // CreateAnimalListing	Vytvoří a uloží nový listing + napojí/vytvoří entitu animal.	
    // UpdateAnimalListing	Upraví existující listing (obrázek,description ad.)	
    // UpdateListingStatus 	Aktivuje nebo deaktivuje stav listingu.	(enum inactive=1/active=2)
    // DeleteAnimalListing	Bezpečně odstraní listing.	
    // GetListingById	Načte údaje o vybraném listingu podle jeho ID.	

}