using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Infrastructure.Database.Seeding
{
    internal class AdoptionInit
    {
        // One Adoption for the Accepted request (id 3, Jan -> Bella).
        public IList<Adoption> GetAdoption1()
        {
            IList<Adoption> adoptions = new List<Adoption>();

            adoptions.Add(new Adoption
            {
                Id = 1,
                AdoptionRequestId = 3
            });

            return adoptions;
        }
    }
}
