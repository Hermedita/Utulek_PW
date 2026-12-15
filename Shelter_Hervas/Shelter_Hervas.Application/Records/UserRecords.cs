using Shelter_Hervas.Domain.Entities.enums;
using Shelter_Hervas.Domain.Entities.Interfaces;

namespace Shelter_Hervas.Application.Records
{

    internal record UserRecords<TKey> : IUser<TKey> where TKey : notnull
    {
        public required TKey Id { get; set; }
        public required string UserName { get; set; }
        public required string Email { get; set; }
        public required RoleEnum Role { get; set; }
    }
}