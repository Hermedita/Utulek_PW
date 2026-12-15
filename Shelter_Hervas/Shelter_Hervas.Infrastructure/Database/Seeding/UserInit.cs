using Shelter_Hervas.Infrastructure.Identity;

namespace Shelter_Hervas.Infrastructure.Database.Seeding
{
    internal class UserInit
    {
        // HasData must be constant, so the password hashes were generated once (Identity V3 format:
        // PBKDF2-HMAC-SHA512, 100000 iterations) and are stored here as text.
        // Log in with the e-mail address:
        //   admin@hervas.cz   Admin123!
        //   manager@hervas.cz Manager123!
        //   jan@example.com   Jan12345!
        public IList<User> GetUser1()
        {
            IList<User> users = new List<User>();

            users.Add(new User
            {
                Id = 1,
                UserName = "Admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@hervas.cz",
                NormalizedEmail = "ADMIN@HERVAS.CZ",
                EmailConfirmed = true,
                // password: Admin123!
                PasswordHash = "AQAAAAIAAYagAAAAEO679UZ+ypUbhLgZtZpB76H+R+Rnw5zkaaTKdqerU+yE5vCSo8FvlBzZV1D4NPCOyg==",
                SecurityStamp = "2F4EC13506BC48F7AEA61B1E64CC4BE6",
                ConcurrencyStamp = "e973af81-f8e8-4f48-a51e-733ebd3fdc75",
                LockoutEnabled = true,
                AccessFailedCount = 0
            });

            users.Add(new User
            {
                Id = 2,
                UserName = "Manažer",
                NormalizedUserName = "MANAŽER",
                Email = "manager@hervas.cz",
                NormalizedEmail = "MANAGER@HERVAS.CZ",
                EmailConfirmed = true,
                // password: Manager123!
                PasswordHash = "AQAAAAIAAYagAAAAEBRabXISmN6ufYvn41LSfkyYkP90sXZp8nQl61HtKiVaFWkEcTHCnCwhsrsynZPxLA==",
                SecurityStamp = "239A6E374C28490E89B6247EE5EA3329",
                ConcurrencyStamp = "e1df5127-6ff1-4071-b794-5a56b76a400c",
                LockoutEnabled = true,
                AccessFailedCount = 0
            });

            users.Add(new User
            {
                Id = 3,
                UserName = "Jan Novák",
                NormalizedUserName = "JAN NOVÁK",
                Email = "jan@example.com",
                NormalizedEmail = "JAN@EXAMPLE.COM",
                EmailConfirmed = true,
                // password: Jan12345!
                PasswordHash = "AQAAAAIAAYagAAAAEBU+pDVE3s1QtaH301BI9Cao3M+lCqo8UJavMHvYNwL0QOTBpRMKLuJjhAH2J0j6Gw==",
                SecurityStamp = "C0706708B8A6401290D730B506B767AD",
                ConcurrencyStamp = "39f9af61-1489-4a28-9ecb-984b302b57b7",
                LockoutEnabled = true,
                AccessFailedCount = 0
            });

            return users;
        }
    }
}
