using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class AdoptionService : IAdoptionService
{
    private readonly IAdoptionRepository _adoptionRepository;
    public AdoptionService(IAdoptionRepository adoptionRepository)
    {
        _adoptionRepository = adoptionRepository;
    }
 
    public async Task<Adoption?> CreateAdoption(int adoptionRequestId, CancellationToken ct = default)
    {
        if (adoptionRequestId <= 0){return null;}
 
        var existing = await _adoptionRepository.GetByAdoptionRequestIdAsync(adoptionRequestId, ct);
        if (existing is not null){return existing;}
 
        var request = await _adoptionRepository.GetAdoptionRequestAsync(adoptionRequestId, ct);
        if (request is null || request.RequestStatus != RequestStatus.Accepted){return null;}
 
        var adoption = new Adoption { AdoptionRequestId = adoptionRequestId };
        await _adoptionRepository.AddAsync(adoption, ct);
 
        if (await _adoptionRepository.TrySaveChangesAsync(ct)){return adoption;}
 
        return await _adoptionRepository.GetByAdoptionRequestIdAsync(adoptionRequestId, ct);
    }
 
    public Task<IReadOnlyList<Adoption>> GetAdoptions(CancellationToken ct = default) =>
        _adoptionRepository.GetAllWithDetailsAsync(ct);
}

