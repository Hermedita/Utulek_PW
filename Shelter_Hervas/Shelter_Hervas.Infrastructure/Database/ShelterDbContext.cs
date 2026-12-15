using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Validations;
using Shelter_Hervas.Infrastructure.Database.Configuration.ConfigureConventions;
using Shelter_Hervas.Infrastructure.Database.Seeding;
using Shelter_Hervas.Infrastructure.Identity;

namespace Shelter_Hervas.Infrastructure.Database;

public class ShelterDbContext : IdentityDbContext<User, IdentityRole<int>,int>
{
    //Adoption          AdoptionRequest ContactMessages
    //Animal            Breed           Species
    //Donation          Payment
    //AnimalListing     Location
    
    //Adoption
    public DbSet<Adoption>Adoptions{get;set;}
    public DbSet<AdoptionRequest>AdoptionRequests{get;set;}
    public DbSet<ContactMessage> ContactMessages { get; set; }

    //Animal
    public DbSet<Animal>Animals{get;set;}
    public DbSet<Breed>Breeds{get;set;}
    public DbSet<Species> Species{get;set;}

    //Pay
    public DbSet<Donation> Donations{get;set;}
    public DbSet<Payment> Payments{get;set;}

    //Listing
    public DbSet<AnimalListing>AnimalListings{get;set;}
    public DbSet<Location> Locations{get;set;}
    

    
    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.EnumConventions();
    }
 
    public ShelterDbContext(DbContextOptions<ShelterDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {        
        base.OnModelCreating(modelBuilder);
        
        //load config entities
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShelterDbContext).Assembly);
        
        
        modelBuilder.Entity<IdentityRole<int>>().HasData(new RoleInit().GetRole1());
        modelBuilder.Entity<User>().HasData(new UserInit().GetUser1());
        modelBuilder.Entity<IdentityUserRole<int>>().HasData(new UserRoleInit().GetUserRole1());

        modelBuilder.Entity<Location>().HasData(new LocationInit().GetLocation1());
        modelBuilder.Entity<Species>().HasData(new SpeciesInit().GetSpecies1());
        modelBuilder.Entity<Breed>().HasData(new BreedInit().GetBreed1());
        modelBuilder.Entity<Animal>().HasData(new AnimalInit().GetAnimal1());
        modelBuilder.Entity<AnimalListing>().HasData(new AnimalListingInit().GetAnimalListing1());

        modelBuilder.Entity<Payment>().HasData(new PaymentInit().GetPayment1());
        modelBuilder.Entity<Donation>().HasData(new DonationInit().GetDonation1());

        modelBuilder.Entity<AdoptionRequest>().HasData(new AdoptionRequestInit().GetAdoptionRequest1());
        modelBuilder.Entity<Adoption>().HasData(new AdoptionInit().GetAdoption1());

        modelBuilder.Entity<ContactMessage>().HasData(new ContactMessageInit().GetContactMessage1());

       /*
        // HasData -- Seeding
        AdoptionInit adoptionInit = new AdoptionInit();
        modelBuilder.Entity<Adoption>().HasData(adoptionInit.GetAdoption1());
        
        AdoptionRequestInit adoptionRequestInit = new AdoptionRequestInit();
        modelBuilder.Entity<AdoptionRequest>().HasData(adoptionRequestInit.GetAdoptionRequest1());
        
        AnimalInit animalInit = new AnimalInit();
        modelBuilder.Entity<Animal>().HasData(animalInit.GetAnimal1());
        
        BreedInit breedInit = new BreedInit();
        modelBuilder.Entity<Breed>().HasData(breedInit.GetBreed1());
        
        SpeciesInit speciesInit = new SpeciesInit();
        modelBuilder.Entity<Species>().HasData(speciesInit.Getspecies1());
        
        DonationsInit donationsInit = new DonationsInit();
        modelBuilder.Entity<Donation>().HasData(donationsInit.GetDonation1());
        
        PaymentInit paymentInit = new PaymentInit();
        modelBuilder.Entity<Payment>().HasData(paymentInit.GetPayment1());
        
        AnimalListingInit animalListingInit = new AnimalListingInit();
        modelBuilder.Entity<AnimalListing>().HasData(animalListingInit.GetAnimalListing1());
        
        LocationInit locationInit = new LocationInit();
        modelBuilder.Entity<Location>().HasData(locationInit.GetLocation1());*/
    }
    
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ValidateChanges();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ValidateChanges();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ValidateChanges()
    {
        var entities = ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified)
            .Select(e => e.Entity);

        EntityInputValidator.Validate(entities);
    }
    
}