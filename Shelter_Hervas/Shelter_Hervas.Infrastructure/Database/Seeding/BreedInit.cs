using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Infrastructure.Database.Seeding
{
    internal class BreedInit
    {
        public IList<Breed> GetBreed1()
        {
            IList<Breed> breeds = new List<Breed>();

            breeds.Add(new Breed
            {
                Id = 1,
                BreedName = "Teriér",
                SpeciesId = 2 // Pes
            });

            breeds.Add(new Breed
            {
                Id = 2,
                BreedName = "Ovčák",
                SpeciesId = 2 // Pes
            });

            breeds.Add(new Breed
            {
                Id = 3,
                BreedName = "Korela",
                SpeciesId = 3 // Papoušek
            });

            breeds.Add(new Breed
            {
                Id = 4,
                BreedName = "Africký",
                SpeciesId = 4 // Slon
            });

            breeds.Add(new Breed
            {
                Id = 5,
                BreedName = "Zakrslý",
                SpeciesId = 6 // Králík
            });

            return breeds;
        }
    }
}
