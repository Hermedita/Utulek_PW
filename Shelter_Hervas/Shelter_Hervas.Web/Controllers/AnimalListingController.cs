using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Web.Controllers;

public class AnimalListingController : Controller
{
    //animallisting
        //getanimallistings
        //getlistingbyid
    private readonly IAnimalListingService _listingService;

    public AnimalListingController(IAnimalListingService listingService)
    {
        _listingService = listingService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAnimalListings(bool onlyActive = true, CancellationToken ct = default)
    {
        var listings = await _listingService.GetAnimalListings(onlyActive, ct);
        return Ok(listings.Select(ToDto));
    }

    [HttpGet]
    public async Task<IActionResult> GetListingById(int listingId, CancellationToken ct = default)
    {
        var listing = await _listingService.GetListingById(listingId, ct);
        return listing is null ? NotFound() : Ok(ToDto(listing));
    }

    private static object ToDto(AnimalListing listing) => new
    {
        listing.Id,
        listing.AnimalId,
        listing.LocationId,
        ListingStatus = listing.ListingStatus.ToString(),
        listing.Intro,
        listing.Description,
        listing.Care,
        listing.Image
    };
}