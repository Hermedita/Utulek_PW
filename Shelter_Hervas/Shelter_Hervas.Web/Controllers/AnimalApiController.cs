using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Web.Controllers;

[ApiController]
[Route("api/animals")]
public class AnimalApiController : ControllerBase
{
    private readonly IAnimalService _service;
    private readonly IWebHostEnvironment _environment;

    public AnimalApiController(IAnimalService service, IWebHostEnvironment environment)
    {
        _service = service;
        _environment = environment;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok((await _service.GetAll()).Select(ToResponse));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] AnimalRequest request)
    {
        var animal = ToEntity(request);
        var created = await _service.Add(animal);
        return Ok(ToResponse(created));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] AnimalRequest request)
    {
        var animal = ToEntity(request);
        animal.Id = id;
        return await _service.Update(animal) ? Ok(ToResponse(animal)) : NotFound();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
        => await _service.Delete(id) ? Ok() : NotFound();

    [HttpPost("upload")]
    [Authorize(Roles = "Admin,Manager")]
    [RequestSizeLimit(5_000_000)]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file is null || file.Length == 0 || !file.ContentType.StartsWith("image/"))
        {
            return BadRequest(new { message = "Je nutné nahrát obrázek." });
        }

        var uploads = Path.Combine(_environment.WebRootPath, "uploads");
        Directory.CreateDirectory(uploads);
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(uploads, fileName);
        await using var stream = System.IO.File.Create(path);
        await file.CopyToAsync(stream);
        return Ok(new { url = $"/uploads/{fileName}" });
    }

    private static Animal ToEntity(AnimalRequest request) => new()
    {
        Name = request.Name?.Trim(),
        Type = request.Type?.Trim(),
        Age = request.Age,
        Gender = Enum.TryParse<GenderEnum>(request.Gender, true, out var gender) ? gender : null,
        SpeciesId = request.SpeciesId,
        BreedId = request.BreedId,
        Adoptable = request.Adoptable,
        Image = request.Image,
        Intro = request.Intro,
        Description = request.Description,
        Care = request.Care,
        Location = request.Location
    };

    private static object ToResponse(Animal animal) => new
    {
        id = animal.Id,
        name = animal.Name,
        age = animal.Age,
        gender = animal.Gender?.ToString(),
        type = animal.Type ?? animal.Species?.SpeciesName ?? "Jiné",
        speciesId = animal.SpeciesId,
        breedId = animal.BreedId,
        adoptable = animal.Adoptable,
        status = "Active",
        image = animal.Image,
        intro = animal.Intro,
        text = animal.Description,
        care = animal.Care,
        location = animal.Location
    };

    public sealed record AnimalRequest(
        string? Name, string? Type, int? Age, string? Gender, int SpeciesId, int? BreedId,
        bool Adoptable, string? Image, string? Intro, string? Description,
        string? Care, string? Location);
}
