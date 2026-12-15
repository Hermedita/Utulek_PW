using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Web.Areas.Manager.Controllers;

[Area("Manager")]
[Authorize(Roles = "Manager,Admin")]
public class ManagerController : Controller 
{
    private readonly ISpeciesService _speciesService;
    private readonly IPaymentService _paymentService;
    private readonly ILocationService _locationService;
    private readonly IDonationService _donationService;
    private readonly IBreedService _breedService;
    private readonly IAnimalService _animalService;
    private readonly IAnimalListingService _listingService;
    private readonly IAdoptionRequestService _requestService;

    public ManagerController(
        ISpeciesService speciesService,
        IPaymentService paymentService,
        ILocationService locationService,
        IDonationService donationService,
        IBreedService breedService,
        IAnimalService animalService,
        IAnimalListingService listingService,
        IAdoptionRequestService requestService)
    {
        _speciesService = speciesService;
        _paymentService = paymentService;
        _locationService = locationService;
        _donationService = donationService;
        _breedService = breedService;
        _animalService = animalService;
        _listingService = listingService;
        _requestService = requestService;
    }

    // --- Species ---

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSpecies(string speciesName, CancellationToken ct = default)
    {
        var species = await _speciesService.AddSpecies(speciesName, ct);
        return species is null ? BadRequest("Druh se nepodařilo přidat.") : Ok(ToSpeciesDto(species));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSpecies(int speciesId, string speciesName, CancellationToken ct = default)
    {
        var updated = await _speciesService.UpdateSpecies(speciesId, speciesName, ct);
        return updated ? Ok() : BadRequest("Druh se nepodařilo upravit.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSpecies(int speciesId, CancellationToken ct = default)
    {
        var deleted = await _speciesService.DeleteSpecies(speciesId, ct);
        return deleted ? Ok() : BadRequest("Druh se nepodařilo smazat (může být používán).");
    }

    // --- Payment ---

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePaymentStatus(int paymentId, PaymentStatus status, CancellationToken ct = default)
    {
        var updated = await _paymentService.UpdatePaymentStatus(paymentId, status, ct);
        return updated ? Ok() : BadRequest("Stav platby se nepodařilo změnit.");
    }

    // --- Location ---

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateLocation(string place, CancellationToken ct = default)
    {
        var location = await _locationService.CreateLocation(place, ct);
        return location is null ? BadRequest("Lokaci se nepodařilo vytvořit.") : Ok(ToLocationDto(location));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateLocation(int locationId, string place, CancellationToken ct = default)
    {
        var updated = await _locationService.UpdateLocation(locationId, place, ct);
        return updated ? Ok() : BadRequest("Lokaci se nepodařilo upravit.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteLocation(int locationId, CancellationToken ct = default)
    {
        var deleted = await _locationService.DeleteLocation(locationId, ct);
        return deleted ? Ok() : BadRequest("Lokaci se nepodařilo smazat (může být používána).");
    }

    // --- Donation ---

    [HttpGet]
    public async Task<IActionResult> GetAllDonations(CancellationToken ct = default)
    {
        var donations = await _donationService.GetAllDonations(ct);
        return Ok(donations.Select(ToDonationDto));
    }

    // --- Breed ---

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBreed(int speciesId, string breedName, CancellationToken ct = default)
    {
        var breed = await _breedService.CreateBreed(speciesId, breedName, ct);
        return breed is null ? BadRequest("Plemeno se nepodařilo vytvořit.") : Ok(ToBreedDto(breed));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateBreed(int breedId, string breedName, CancellationToken ct = default)
    {
        var updated = await _breedService.UpdateBreed(breedId, breedName, ct);
        return updated ? Ok() : BadRequest("Plemeno se nepodařilo upravit.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBreed(int breedId, CancellationToken ct = default)
    {
        var deleted = await _breedService.DeleteBreed(breedId, ct);
        return deleted ? Ok() : BadRequest("Plemeno se nepodařilo smazat (může být používáno).");
    }

    // --- Animal ---
    [HttpGet]
    public IActionResult CreateAnimal()
    {
        return View();
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAnimal(CreateAnimalRequest request, CancellationToken ct = default)
    {
        var animal = await _animalService.CreateAnimal(request, ct);
        return animal is null ? BadRequest("Zvíře se nepodařilo vytvořit.") : Ok(ToAnimalDto(animal));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateAnimalAdoptable(int animalId, bool adoptable, CancellationToken ct = default)
    {
        var updated = await _animalService.UpdateAnimalAdoptable(animalId, adoptable, ct);
        return updated ? Ok() : BadRequest("Stav adopce zvířete se nepodařilo změnit.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateAnimal(UpdateAnimalRequest request, CancellationToken ct = default)
    {
        var updated = await _animalService.UpdateAnimal(request, ct);
        return updated ? Ok() : BadRequest("Zvíře se nepodařilo upravit.");
    }

    // --- AnimalListing ---

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAnimalListing(CreateAnimalListingRequest request, CancellationToken ct = default)
    {
        var listing = await _listingService.CreateAnimalListing(request, ct);
        return listing is null ? BadRequest("Inzerát se nepodařilo vytvořit.") : Ok(ToListingDto(listing));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateAnimalListing(UpdateAnimalListingRequest request, CancellationToken ct = default)
    {
        var updated = await _listingService.UpdateAnimalListing(request, ct);
        return updated ? Ok() : BadRequest("Inzerát se nepodařilo upravit.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateListingStatus(int listingId, ListingStatus status, CancellationToken ct = default)
    {
        var updated = await _listingService.UpdateListingStatus(listingId, status, ct);
        return updated ? Ok() : BadRequest("Stav inzerátu se nepodařilo změnit.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAnimalListing(int listingId, CancellationToken ct = default)
    {
        var deleted = await _listingService.DeleteAnimalListing(listingId, ct);
        return deleted ? Ok() : NotFound();
    }

    // --- AdoptionRequest ---

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateRequestStatus(int requestId, RequestStatus newStatus, CancellationToken ct = default)
    {
        var actorUserId = GetCurrentUserId();
        if (actorUserId is null)
            return Unauthorized();

        var actorIsStaff = User.IsInRole("Manager") || User.IsInRole("Admin");
        var updated = await _requestService.UpdateRequestStatus(requestId, newStatus, actorUserId.Value, actorIsStaff, ct);
        return updated ? Ok() : BadRequest("Stav žádosti se nepodařilo změnit.");
    }

    private int? GetCurrentUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(rawId, out var id) ? id : null;
    }

    // --- DTOs ---

    private static object ToSpeciesDto(Species s) => new { s.Id, s.SpeciesName };
    private static object ToLocationDto(Location l) => new { l.Id, l.Place };
    private static object ToDonationDto(Donation d) => new { d.Id, d.UserId };
    private static object ToBreedDto(Breed b) => new { b.Id, b.BreedName, b.SpeciesId };
    private static object ToAnimalDto(Animal a) => new
    {
        a.Id, a.Name, a.Type, a.Age, Gender = a.Gender.ToString(), a.SpeciesId, a.BreedId, a.Adoptable
    };
    private static object ToListingDto(AnimalListing l) => new
    {
        l.Id, l.AnimalId, l.LocationId, ListingStatus = l.ListingStatus.ToString(), l.Intro, l.Description, l.Care, l.Image
    };
    
    private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

    // [HttpPost]
    // [ValidateAntiForgeryToken]
    // [RequestSizeLimit(5 * 1024 * 1024)]
    // public async Task<IActionResult> UploadImage(IFormFile file, CancellationToken ct = default)
    // {
    //     if (file is null || file.Length == 0)
    //         return BadRequest("Soubor je prázdný.");
    //
    //     var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
    //     if (!AllowedImageExtensions.Contains(ext) || !file.ContentType.StartsWith("image/"))
    //         return BadRequest("Povolené jsou jen obrázky (jpg, png, webp, gif).");
    //
    //     var folder = Path.Combine(_env.WebRootPath, "images", "animals");
    //     Directory.CreateDirectory(folder);
    //
    //     // Název vždy generujte sami, nikdy nepoužívejte file.FileName (path traversal)
    //     var fileName = $"{Guid.NewGuid():N}{ext}";
    //     await using (var stream = System.IO.File.Create(Path.Combine(folder, fileName)))
    //         await file.CopyToAsync(stream, ct);
    //
    //     return Ok(new { path = $"/images/animals/{fileName}" });
    // }
}