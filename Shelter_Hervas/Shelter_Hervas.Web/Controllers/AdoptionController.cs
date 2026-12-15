using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Web.Controllers;

public class AdoptionController : Controller
{
    private readonly IAdoptionService _adoptionService;
    public AdoptionController(IAdoptionService adoptionRepository)
    {
        _adoptionService = adoptionRepository;
    }
    
    [HttpGet]
    public async Task<ActionResult> GetAdoptions(CancellationToken ct = default)
    {
        var adoptions = await _adoptionService.GetAdoptions(ct);
        return Ok(adoptions.Select(ToDto));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAdoption(int adoptionRequestId, CancellationToken ct = default)
    {
        var adoption = await _adoptionService.CreateAdoption(adoptionRequestId, ct);
        if (adoption is null)
            return BadRequest("Adopci se nepodařilo vytvořit.");

        return Ok(ToDto(adoption));
    }
    private static object ToDto(Adoption adoption) => new
    {
        adoption.Id,
        adoption.AdoptionRequestId
    };
    
    //adoption
        //getadoption
        // Task<IReadOnlyList<Adoption>> GetAdoptions(CancellationToken ct = default);
        // public Task<IReadOnlyList<Adoption>> GetAdoptions(CancellationToken ct = default) =>
        //     _adoptionRepository.GetAllWithDetailsAsync(ct);
    
}
