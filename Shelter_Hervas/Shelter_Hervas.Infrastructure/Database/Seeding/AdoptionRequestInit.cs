using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Infrastructure.Database.Seeding
{
    internal class AdoptionRequestInit
    {
        // RequestStatusChangedAt stays null on purpose: the background timer only resets requests
        // that have a date, so these test rows keep their status.
        public IList<AdoptionRequest> GetAdoptionRequest1()
        {
            IList<AdoptionRequest> requests = new List<AdoptionRequest>();

            requests.Add(new AdoptionRequest
            {
                Id = 1,
                RequestStatus = RequestStatus.Processing,
                RequestStatusChangedAt = null,
                AnimalId = 1, // Mína
                UserId = 3 // Jan Novák
            });

            requests.Add(new AdoptionRequest
            {
                Id = 2,
                RequestStatus = RequestStatus.Rejected,
                RequestStatusChangedAt = null,
                AnimalId = 2, // Max
                UserId = 3 // Jan Novák
            });

            requests.Add(new AdoptionRequest
            {
                Id = 3,
                RequestStatus = RequestStatus.Accepted,
                RequestStatusChangedAt = null,
                AnimalId = 9, // Bella
                UserId = 3 // Jan Novák
            });

            return requests;
        }
    }
}
