using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Application.Abstraction;

public interface IAdoptionRequestService
{
    Task<AdoptionRequest?> CreateAdoptionRequest(int userId, int animalId, CancellationToken ct = default);
    Task<bool> SecureCheckAdoption(int userId, int animalId, CancellationToken ct = default);
 
    //   NotRequested -> Processing   only the owner of the request
    //   Processing   -> Cancelled    only the owner of the request
    //   Processing   -> Accepted     only admin/manager (and not for their own request)
    //   Processing   -> Rejected     only admin/manager (and not for their own request)
    // NotRequested auto po timeru
    // actorUserId / actorIsStaff must come from the logged-in user, never from the request body.
    Task<bool> UpdateRequestStatus(int requestId, RequestStatus newStatus, int actorUserId, bool actorIsStaff, CancellationToken ct = default);
 
    // Timer job: Accepted/Rejected/Cancelled requests older than the given age go back to NotRequested.
    Task<int> ResetExpiredRequestStatuses(TimeSpan olderThan, CancellationToken ct = default);
 
    Task<IReadOnlyList<AdoptionRequest>> GetAdoptionRequests(CancellationToken ct = default);
    Task<IReadOnlyList<AdoptionRequest>> FilterAdoptionRequestByUser(int userId, CancellationToken ct = default);
}