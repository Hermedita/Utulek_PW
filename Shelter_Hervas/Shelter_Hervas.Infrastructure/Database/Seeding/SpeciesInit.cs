using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Infrastructure.Database.Seeding
{
    internal class SpeciesInit
    {
        public IList<Species> GetSpecies1()
        {
            IList<Species> species = new List<Species>();

            species.Add(new Species
            {
                Id = 1,
                SpeciesName = "Kočka"
            });

            species.Add(new Species
            {
                Id = 2,
                SpeciesName = "Pes"
            });

            species.Add(new Species
            {
                Id = 3,
                SpeciesName = "Papoušek"
            });

            species.Add(new Species
            {
                Id = 4,
                SpeciesName = "Slon"
            });

            species.Add(new Species
            {
                Id = 5,
                SpeciesName = "Velbloud"
            });

            species.Add(new Species
            {
                Id = 6,
                SpeciesName = "Králík"
            });

            species.Add(new Species
            {
                Id = 7,
                SpeciesName = "Kůň"
            });

            return species;
        }
    }
}
