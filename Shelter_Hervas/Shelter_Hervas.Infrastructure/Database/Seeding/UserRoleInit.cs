using Microsoft.AspNetCore.Identity;

namespace Shelter_Hervas.Infrastructure.Database.Seeding
{
    internal class UserRoleInit
    {
        // Admin -> Admin, Manager -> Manager, Jan -> User
        public IList<IdentityUserRole<int>> GetUserRole1()
        {
            IList<IdentityUserRole<int>> userRoles = new List<IdentityUserRole<int>>();

            userRoles.Add(new IdentityUserRole<int>
            {
                UserId = 1,
                RoleId = 1
            });

            userRoles.Add(new IdentityUserRole<int>
            {
                UserId = 2,
                RoleId = 2
            });

            userRoles.Add(new IdentityUserRole<int>
            {
                UserId = 3,
                RoleId = 3
            });

            return userRoles;
        }
    }
}
