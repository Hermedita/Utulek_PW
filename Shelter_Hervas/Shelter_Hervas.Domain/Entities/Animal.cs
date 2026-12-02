using System.ComponentModel.DataAnnotations.Schema;
using Shelter_Hervas.Domain.Entities.enums;
using System.ComponentModel.DataAnnotations;

namespace Shelter_Hervas.Domain.Entities
{
    [Table(nameof(Animal))]
    public class Animal : Entity<int>
    {
        public string? Name { get; set; }

        [MaxLength(50)]
        public string? Type { get; set; }
        
        //TODO: Validate age input range
        [Range(0,150)]
        public int? Age { get; set; }
        
        public GenderEnum? Gender { get; set; }
        
        public int SpeciesId { get; set; }
        public Species Species { get; set; } = null!;
        
        public int? BreedId { get; set; }
        public Breed? Breed { get; set; }
        
        public required bool Adoptable{ get; set; }

        [MaxLength(500)]
        public string? Image { get; set; }

        [MaxLength(500)]
        public string? Intro { get; set; }

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(500)]
        public string? Care { get; set; }

        [MaxLength(250)]
        public string? Location { get; set; }
        
        public ICollection<AnimalListing> AnimalListings { get; set; } = new List<AnimalListing>();
        public ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
    }
}