using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Infrastructure.Database.Seeding
{
    internal class LocationInit
    {
        public IList<Location> GetLocation1()
        {
            IList<Location> locations = new List<Location>();

            locations.Add(new Location
            {
                Id = 1,
                Place = "Dočasná péče HERVAS"
            });

            locations.Add(new Location
            {
                Id = 2,
                Place = "Azyl HERVAS"
            });

            locations.Add(new Location
            {
                Id = 3,
                Place = "Záchranný areál HERVAS"
            });

            locations.Add(new Location
            {
                Id = 4,
                Place = "Veterinární stanice"
            });

            return locations;
        }
    }
}
