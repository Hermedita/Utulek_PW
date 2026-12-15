using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Web.Controllers;

public class AnimalController : Controller
{
    //animal
        //getallanimals
        //getanimalbyid
        //filterbygenders
    private readonly IAnimalService _animalService;

    public AnimalController(IAnimalService animalService)
    {
        _animalService = animalService;
    }
    
    [HttpGet]
    public IActionResult Index() => View();
    
    [HttpGet]
    public IActionResult Details(int id)
    {
        ViewBag.ListingId = id;
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAnimals(CancellationToken ct = default)
    {
        var animals = await _animalService.GetAllAnimals(ct);
        return Ok(animals.Select(ToAnimalDto));
    }

    [HttpGet]
    public async Task<IActionResult> GetAnimalById(int animalId, CancellationToken ct = default)
    {
        var animal = await _animalService.GetAnimalById(animalId, ct);
        return animal is null ? NotFound() : Ok(ToAnimalDto(animal));
    }

    private static object ToAnimalDto(Animal animal) => new
    {
        animal.Id,
        animal.Name,
        animal.Type,
        animal.Age,
        Gender = animal.Gender.ToString(),
        animal.SpeciesId,
        animal.BreedId,
        animal.Adoptable
    };
        
}