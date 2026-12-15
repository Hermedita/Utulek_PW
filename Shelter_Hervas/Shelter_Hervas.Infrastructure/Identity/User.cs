using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces;
using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Infrastructure.Identity
{
    public class User : IdentityUser<int>, IUser<int>
    {
        [NotMapped]
        public string LoginName
        {
            get => UserName ?? string.Empty; 
            set => UserName = value;
        }
        [NotMapped]
        public virtual RoleEnum Role { get; set; } = RoleEnum.User;
        
        public DateTime? DeletedAt { get; set; }
        
        [NotMapped]
        public bool IsDeleted => DeletedAt is not null;
        
        public ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
        public ICollection<ContactMessage> ContactMessages { get; set; } = new List<ContactMessage>();
        public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    }
}