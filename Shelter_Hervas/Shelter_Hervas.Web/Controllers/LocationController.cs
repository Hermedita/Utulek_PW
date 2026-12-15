using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Web.Controllers;

public class LocationController : Controller
{
    //Location
        //GetLocations
        private readonly ILocationService _locationService;

        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetLocations(CancellationToken ct = default)
        {
            var locations = await _locationService.GetLocations(ct);
            return Ok(locations.Select(ToDto));
        }

        // Adjust property names (e.g. Name, City, Address) to match your Location entity.
        private static object ToDto(Location location) => new
        {
            location.Id,
            location.Place
        };
}