using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Web.Controllers;

public class BreedAndSpeciesController : Controller
{
    //Breed
        //GetBreed
        //GetBreeds
        //GetFilterByBreedId
    //Species
        //GetSpecies
        //GetFilterBySpeciesId
        
        private readonly IBreedService _breedService;
        private readonly ISpeciesService _speciesService;

        public BreedAndSpeciesController(
            IBreedService breedService,
            ISpeciesService speciesService)
        {
            _breedService = breedService;
            _speciesService = speciesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBreed(int breedId, CancellationToken ct = default)
        {
            var breed = await _breedService.GetBreed(breedId, ct);
            return breed is null ? NotFound() : Ok(ToBreedDto(breed));
        }

        [HttpGet]
        public async Task<IActionResult> GetBreeds(int? speciesId = null, CancellationToken ct = default)
        {
            var breeds = await _breedService.GetBreeds(speciesId, ct);
            return Ok(breeds.Select(ToBreedDto));
        }

        [HttpGet]
        public async Task<IActionResult> GetSpecies(CancellationToken ct = default)
        {
            var species = await _speciesService.GetSpecies(ct);
            return Ok(species.Select(ToSpeciesDto));
        }

        private static object ToBreedDto(Breed breed) => new
        {
            breed.Id,
            breed.BreedName,
            breed.SpeciesId
        };

        private static object ToSpeciesDto(Species species) => new
        {
            species.Id,
            species.SpeciesName
        };
}