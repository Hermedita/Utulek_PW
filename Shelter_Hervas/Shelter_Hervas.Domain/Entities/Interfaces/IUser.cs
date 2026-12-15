using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Domain.Entities.Interfaces;

public interface IUser<TKey> : IEntity<TKey> where TKey : notnull
{
    RoleEnum Role { get; set; }
    string UserName { get; set; }
    string Email { get; set; }
}
