using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class AdoptionRequestService : IAdoptionRequestService
{
    private const RequestStatus InitialStatus = RequestStatus.Processing;
    private static readonly RequestStatus[] BlockingStatuses = { RequestStatus.Processing, RequestStatus.Accepted };
    private readonly IAdoptionRequestRepository _requestRepository;
    private readonly IAdoptionService _adoptionService;
    
    public AdoptionRequestService(IAdoptionRequestRepository requestRepository, IAdoptionService adoptionService)
    {
        _requestRepository = requestRepository;
        _adoptionService = adoptionService;
    }
 
    public async Task<AdoptionRequest?> CreateAdoptionRequest(int userId, int animalId, CancellationToken ct = default)
    {
        if (userId <= 0 || animalId <= 0 || !await _requestRepository.UserExistsAsync(userId, ct)){return null;}
 
        var animal = await _requestRepository.GetAnimalAsync(animalId, ct);
        if (animal is null || !animal.Adoptable){return null;}
 
        if (!await SecureCheckAdoption(userId, animalId, ct)){return null;}
 
        var request = new AdoptionRequest
        {
            RequestStatus = InitialStatus,
            UserId = userId,
            AnimalId = animalId,
            RequestStatusChangedAt = DateTime.UtcNow
        };
 
        await _requestRepository.AddAsync(request, ct);
        await _requestRepository.SaveChangesAsync(ct);
        return request;
    }
 
    public async Task<bool> SecureCheckAdoption(int userId, int animalId, CancellationToken ct = default) =>
        !await _requestRepository.HasRequestAsync(userId, animalId, BlockingStatuses, ct);
 
    public async Task<bool> UpdateRequestStatus(
        int requestId, RequestStatus newStatus, int actorUserId, bool actorIsStaff, CancellationToken ct = default)
    {
        var request = await _requestRepository.GetByIdAsync(requestId, ct);
        if (request is null){return false;}
 
        var isOwner = request.UserId == actorUserId;
        var current = request.RequestStatus;
        bool allowed;
 
        if (current == RequestStatus.NotRequested && newStatus == RequestStatus.Processing) {allowed = isOwner && await CanStartAsync(request, ct);}
        else {allowed = (current, newStatus) switch
            {
                (RequestStatus.Processing, RequestStatus.Cancelled) => isOwner,
                (RequestStatus.Processing, RequestStatus.Accepted) => actorIsStaff && !isOwner,
                (RequestStatus.Processing, RequestStatus.Rejected) => actorIsStaff && !isOwner,
                _ => false // manual NotRequested => timer
            };
        }
 
        if (!allowed){return false;}
 
        request.RequestStatus = newStatus;
        request.RequestStatusChangedAt = DateTime.UtcNow;
 
        _requestRepository.Update(request);
        await _requestRepository.SaveChangesAsync(ct);
        return true;
    }
 
    public async Task<int> ResetExpiredRequestStatuses(TimeSpan olderThan, CancellationToken ct = default)
    {
        var expired = await _requestRepository.GetExpiredStatusRequestsAsync(DateTime.UtcNow - olderThan, ct);
        if (expired.Count == 0){return 0;}
 
        foreach (var request in expired)
        {
            request.RequestStatus = RequestStatus.NotRequested;
            request.RequestStatusChangedAt = null;
        }
        await _requestRepository.SaveChangesAsync(ct);
        return expired.Count;
    }
 
    public Task<IReadOnlyList<AdoptionRequest>> GetAdoptionRequests(CancellationToken ct = default) =>
        _requestRepository.GetAllWithDetailsAsync(ct);
 
    public Task<IReadOnlyList<AdoptionRequest>> FilterAdoptionRequestByUser(int userId, CancellationToken ct = default) =>
        _requestRepository.GetByUserIdAsync(userId, ct);
 
    private async Task<bool> CanStartAsync(AdoptionRequest request, CancellationToken ct)
    {
        if (!await SecureCheckAdoption(request.UserId, request.AnimalId, ct)){return false;}
 
        var animal = await _requestRepository.GetAnimalAsync(request.AnimalId, ct);
        return animal is { Adoptable: true };
    }
}