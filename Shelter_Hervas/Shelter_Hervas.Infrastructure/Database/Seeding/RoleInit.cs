using Microsoft.AspNetCore.Identity;

namespace Shelter_Hervas.Infrastructure.Database.Seeding
{
    internal class RoleInit
    {
        public IList<IdentityRole<int>> GetRole1()
        {
            IList<IdentityRole<int>> roles = new List<IdentityRole<int>>();

            roles.Add(new IdentityRole<int>
            {
                Id = 1,
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "b5466475-4e7a-43df-9899-9a3a3af0fe0e" //A random value that should change whenever a role is persisted to the store
            });

            roles.Add(new IdentityRole<int>
            {
                Id = 2,
                Name = "Manager",
                NormalizedName = "MANAGER",
                ConcurrencyStamp = "d6ba7de0-771d-45e4-a354-a86752e04710"
            });

            roles.Add(new IdentityRole<int>
            {
                Id = 3,
                Name = "User",
                NormalizedName = "USER",
                ConcurrencyStamp = "807ceb95-1af6-4da8-8788-6ee0984d9046"
            });

            return roles;
        }
    }
}
