using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Application.Implementation;
using Shelter_Hervas.Domain.Entities.Interfaces;
using Shelter_Hervas.Domain.Entities.Interfaces.Managers;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;
using Shelter_Hervas.Infrastructure.Database;
using Shelter_Hervas.Infrastructure.Database.Seeding;
using Shelter_Hervas.Infrastructure.Identity;
using Shelter_Hervas.Infrastructure.Managers;
using Shelter_Hervas.Infrastructure.Repository;
using Shelter_Hervas.Web.BackgroundJobs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddIdentity<User, IdentityRole<int>>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.User.AllowedUserNameCharacters = string.Empty;
    }).AddEntityFrameworkStores<ShelterDbContext>().AddDefaultTokenProviders();
 
builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Security/Account/Login";
    o.AccessDeniedPath = "/Security/Account/Login";
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
});

builder.Services.AddScoped<IAccountManager<int>, AccountIdentityManager>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IUserService, UserService>();
//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//Adoption////////////////////////////////////////////////////////////
builder.Services.AddScoped<IAdoptionRepository, AdoptionRepository>();
builder.Services.AddScoped<IAdoptionService, AdoptionService>();
//AdoptionRequest/////////////////////////////////////////////////////////////////////
builder.Services.AddScoped<IAdoptionRequestRepository, AdoptionRequestRepository>();
builder.Services.AddScoped<IAdoptionRequestService, AdoptionRequestService>();
builder.Services.AddHostedService<RequestStatusBackground>();   // timer: Accepted/Rejected/Cancelled -> NotRequested
//AnimalListing////////////////////////////////////////////////////////////////
builder.Services.AddScoped<IAnimalListingRepository, AnimalListingRepository>();
builder.Services.AddScoped<IAnimalListingService, AnimalListingService>();
//Animal/////////////////////////////////////////////////////////
builder.Services.AddScoped<IAnimalRepository, AnimalRepository>();
builder.Services.AddScoped<IAnimalService, AnimalService>();
//Breed/////////////////////////////////////////////////////////
builder.Services.AddScoped<IBreedRepository, BreedRepository>();
builder.Services.AddScoped<IBreedService, BreedService>();
//ContactMessage//////////////////////////////////////////////////////////////////
builder.Services.AddScoped<IContactMessageRepository, ContactMessageRepository>();
builder.Services.AddScoped<IMessageService, MessageService>();
//Donation///////////////////////////////////////////////////////////
builder.Services.AddScoped<IDonationRepository, DonationRepository>();
builder.Services.AddScoped<IDonationService, DonationService>();
//Location////////////////////////////////////////////////////////////
builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<ILocationService, LocationService>();
//Payment/////////////////////////////////////////////////////////////
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
//Species///////////////////////////////////////////////////////////
builder.Services.AddScoped<ISpeciesRepository, SpeciesRepository>();
builder.Services.AddScoped<ISpeciesService, SpeciesService>();
//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
/// 
// builder.Services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();
// builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//     .AddCookie(options =>
//     {
//         options.LoginPath = "/Account/Login";
//         options.AccessDeniedPath = "/Account/Login";
//     });

//SQL
//var connectionString = builder.Configuration.GetConnectionString("MySQL");
//var serverVersion = ServerVersion.AutoDetect(connectionString);
//builder.Services.AddDbContext<ShelterDbContext>(optionBuilder => optionBuilder.UseMySql(connectionString, serverVersion));
/*
builder.Services.AddDbContext<ShelterDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("MySQL"),
        new MySqlServerVersion(new Version(8, 0, 36))));
*/
var connectionString = builder.Configuration.GetConnectionString("MySQL") ?? throw new InvalidOperationException("Connection string 'MySQL' not found.");

var csb = new MySqlConnector.MySqlConnectionStringBuilder(connectionString);
Console.WriteLine($"DB target: {csb.Server}:{csb.Port}  db={csb.Database}  user={csb.UserID}");

builder.Services.AddDbContext<ShelterDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36))));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
try
{
    using var tcp = new System.Net.Sockets.TcpClient();
    await tcp.ConnectAsync("127.0.0.1", 3306);
    Console.WriteLine("TCP OK");
}
catch (Exception ex)
{
    Console.WriteLine("TCP FAIL: " + ex.Message);
}

if (app.Environment.IsDevelopment() && !EF.IsDesignTime)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ShelterDbContext>();
    await db.Database.MigrateAsync();
    //await IdentitySeeder.SeedAsync(scope.ServiceProvider);
    //await DatabaseSeeder.SeedAsync(scope.ServiceProvider);
}

app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.UseHttpsRedirection();

app.UseRouting();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// app.MapControllerRoute(
//         name: "areas",
//         pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
//         .WithStaticAssets();
//
// app.MapControllerRoute(
//         name: "default",
//         pattern: "{controller=Home}/{action=Index}/{id?}")
//     .WithStaticAssets();


app.Run();