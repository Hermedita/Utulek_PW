using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Shelter_Hervas.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConcurrencyStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    DeletedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    UserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedUserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedEmail = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EmailConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    PasswordHash = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SecurityStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConcurrencyStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumberConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Location",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Place = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Location", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Payment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PayMethod = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PayDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentStatus = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Refund = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payment", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Species",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    SpeciesName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Species", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProviderKey = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProviderDisplayName = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Value = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Text = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContactMessages_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Donation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PaymentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Donation_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Donation_Payment_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Breed",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    BreedName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SpeciesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Breed", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Breed_Species_SpeciesId",
                        column: x => x.SpeciesId,
                        principalTable: "Species",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Animal",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Type = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Age = table.Column<int>(type: "int", nullable: true),
                    Gender = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SpeciesId = table.Column<int>(type: "int", nullable: false),
                    BreedId = table.Column<int>(type: "int", nullable: true),
                    Adoptable = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Animal", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Animal_Breed_BreedId",
                        column: x => x.BreedId,
                        principalTable: "Breed",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Animal_Species_SpeciesId",
                        column: x => x.SpeciesId,
                        principalTable: "Species",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AdoptionRequest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RequestStatus = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, defaultValue: "NotRequested")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RequestStatusChangedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    AnimalId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdoptionRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdoptionRequest_Animal_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animal",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AdoptionRequest_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AnimalListing",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ListingStatus = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Image = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Care = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Intro = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AnimalId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnimalListing", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnimalListing_Animal_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animal",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AnimalListing_Location_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Location",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Adoption",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    AdoptionRequestId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Adoption", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Adoption_AdoptionRequest_AdoptionRequestId",
                        column: x => x.AdoptionRequestId,
                        principalTable: "AdoptionRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { 1, "b5466475-4e7a-43df-9899-9a3a3af0fe0e", "Admin", "ADMIN" },
                    { 2, "d6ba7de0-771d-45e4-a354-a86752e04710", "Manager", "MANAGER" },
                    { 3, "807ceb95-1af6-4da8-8788-6ee0984d9046", "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "DeletedAt", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { 1, 0, "e973af81-f8e8-4f48-a51e-733ebd3fdc75", null, "admin@hervas.cz", true, true, null, "ADMIN@HERVAS.CZ", "ADMIN", "AQAAAAIAAYagAAAAEO679UZ+ypUbhLgZtZpB76H+R+Rnw5zkaaTKdqerU+yE5vCSo8FvlBzZV1D4NPCOyg==", null, false, "2F4EC13506BC48F7AEA61B1E64CC4BE6", false, "Admin" },
                    { 2, 0, "e1df5127-6ff1-4071-b794-5a56b76a400c", null, "manager@hervas.cz", true, true, null, "MANAGER@HERVAS.CZ", "MANAŽER", "AQAAAAIAAYagAAAAEBRabXISmN6ufYvn41LSfkyYkP90sXZp8nQl61HtKiVaFWkEcTHCnCwhsrsynZPxLA==", null, false, "239A6E374C28490E89B6247EE5EA3329", false, "Manažer" },
                    { 3, 0, "39f9af61-1489-4a28-9ecb-984b302b57b7", null, "jan@example.com", true, true, null, "JAN@EXAMPLE.COM", "JAN NOVÁK", "AQAAAAIAAYagAAAAEBU+pDVE3s1QtaH301BI9Cao3M+lCqo8UJavMHvYNwL0QOTBpRMKLuJjhAH2J0j6Gw==", null, false, "C0706708B8A6401290D730B506B767AD", false, "Jan Novák" }
                });

            migrationBuilder.InsertData(
                table: "Location",
                columns: new[] { "Id", "Place" },
                values: new object[,]
                {
                    { 1, "Dočasná péče HERVAS" },
                    { 2, "Azyl HERVAS" },
                    { 3, "Záchranný areál HERVAS" },
                    { 4, "Veterinární stanice" }
                });

            migrationBuilder.InsertData(
                table: "Payment",
                columns: new[] { "Id", "PayDate", "PayMethod", "PaymentStatus", "Price", "Refund" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), "Karta", "Success", 500.00m, false },
                    { 2, new DateTime(2026, 11, 27, 10, 0, 0, 0, DateTimeKind.Utc), "Bankovní převod", "Success", 1000.00m, false },
                    { 3, new DateTime(2026, 12, 12, 10, 0, 0, 0, DateTimeKind.Utc), "Poštovní holub", "Processing", 250.00m, false },
                    { 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Karta", "Failure", 300.00m, false }
                });

            migrationBuilder.InsertData(
                table: "Species",
                columns: new[] { "Id", "SpeciesName" },
                values: new object[,]
                {
                    { 1, "Kočka" },
                    { 2, "Pes" },
                    { 3, "Papoušek" },
                    { 4, "Slon" },
                    { 5, "Velbloud" },
                    { 6, "Králík" },
                    { 7, "Kůň" }
                });

            migrationBuilder.InsertData(
                table: "Animal",
                columns: new[] { "Id", "Adoptable", "Age", "BreedId", "Gender", "Name", "SpeciesId", "Type" },
                values: new object[,]
                {
                    { 1, true, 7, null, "Samice", "Mína", 1, "Kočka" },
                    { 2, true, 9, null, "Samec", "Max", 2, "Pes" },
                    { 3, false, 12, null, "Samec", "Karim", 3, "Jine" },
                    { 5, true, 8, null, "Samec", "Sahib", 5, "Jine" },
                    { 6, true, 1, null, "Samice", "Líza", 1, "Kočka" },
                    { 7, true, 11, null, "Samec", "Oskar", 2, "Pes" },
                    { 8, false, 3, null, "Samice", "Kiki", 6, "Jine" },
                    { 9, true, 5, null, "Samice", "Bella", 1, "Kočka" },
                    { 10, true, 4, null, "Samec", "Bary", 2, "Pes" },
                    { 11, true, 3, null, "Samice", "Mourka", 1, "Kočka" },
                    { 12, true, 8, null, "Samec", "Rex", 2, "Pes" },
                    { 14, true, 6, null, "Samec", "Felix", 1, "Kočka" },
                    { 15, true, 1, null, "Samec", "Ben", 2, "Pes" },
                    { 16, true, 5, null, "Samice", "Rozárka", 3, "Jine" },
                    { 17, true, 5, null, "Samec", "Charlie", 2, "Pes" },
                    { 18, true, 8, null, "Samice", "Micka", 1, "Kočka" },
                    { 20, true, 2, null, "Samice", "Sněhulka", 1, "Kočka" },
                    { 21, true, 7, null, "Samec", "Dasty", 2, "Pes" },
                    { 22, true, 4, null, "Samec", "Blesk", 7, "Jine" },
                    { 23, true, 4, null, "Samice", "Astra", 1, "Kočka" },
                    { 25, true, 1, null, "Samice", "Lola", 1, "Kočka" },
                    { 26, true, 5, null, "Samec", "Rambo", 2, "Pes" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 3, 3 }
                });

            migrationBuilder.InsertData(
                table: "Breed",
                columns: new[] { "Id", "BreedName", "SpeciesId" },
                values: new object[,]
                {
                    { 1, "Teriér", 2 },
                    { 2, "Ovčák", 2 },
                    { 3, "Korela", 3 },
                    { 4, "Africký", 4 },
                    { 5, "Zakrslý", 6 }
                });

            migrationBuilder.InsertData(
                table: "ContactMessages",
                columns: new[] { "Id", "CreatedAt", "Text", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 12, 9, 0, 0, 0, DateTimeKind.Utc), "Dobrý den, mohl bych se přijet podívat na Mínu? Děkuji.", 3 },
                    { 2, new DateTime(2026, 12, 13, 9, 0, 0, 0, DateTimeKind.Utc), "Chtěl bych se zeptat, jak funguje virtuální adopce koně Blesk.", 3 },
                    { 3, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Utc), "Testovací zpráva od manažera pro kontrolu seznamu v administraci.", 2 }
                });

            migrationBuilder.InsertData(
                table: "Donation",
                columns: new[] { "Id", "PaymentId", "UserId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 3 }
                });

            migrationBuilder.InsertData(
                table: "AdoptionRequest",
                columns: new[] { "Id", "AnimalId", "RequestStatus", "RequestStatusChangedAt", "UserId" },
                values: new object[,]
                {
                    { 1, 1, "Processing", null, 3 },
                    { 2, 2, "Rejected", null, 3 },
                    { 3, 9, "Accepted", null, 3 }
                });

            migrationBuilder.InsertData(
                table: "Animal",
                columns: new[] { "Id", "Adoptable", "Age", "BreedId", "Gender", "Name", "SpeciesId", "Type" },
                values: new object[,]
                {
                    { 4, false, 15, 4, "Samec", "Jumbo", 4, "Jine" },
                    { 13, true, 2, 5, "Samice", "Sisi", 6, "Jine" },
                    { 19, true, 3, 1, "Samec", "Toby", 2, "Pes" },
                    { 24, true, 10, 2, "Samec", "César", 2, "Pes" },
                    { 27, true, 3, 3, "Samice", "Píšťalka", 3, "Jine" }
                });

            migrationBuilder.InsertData(
                table: "AnimalListing",
                columns: new[] { "Id", "AnimalId", "Care", "Description", "Image", "Intro", "ListingStatus", "LocationId" },
                values: new object[,]
                {
                    { 1, 1, "Krmivo a léčba.", "Do péče HERVAS se dostala po náročné rekonvalescenci.", "/img/Kocka/Mina001.png", "Mína je klidná kočka, která potřebuje bezpečí a péči.", "Active", 1 },
                    { 2, 2, "Veterinární kontroly a léky.", "Užívá si klidné stárnutí a procházky.", "/img/Pes/Max001.png", "Přátelský pes, který má rád lidi.", "Active", 1 },
                    { 3, 3, "Krmení a údržba voliéry.", "Získal bezpečný domov v našem areálu.", "/img/Jine/Karim003.png", "Klidný papoušek vyžadující speciální péči.", "Active", 3 },
                    { 5, 5, "Seno, jádro a pastva.", "Zvyklý na venkovní ustájení.", "/img/Jine/Sahib005.png", "Klidný pouštní velbloud.", "Active", 3 },
                    { 6, 6, "Očkování a krmivo.", "Velmi mazlivá a zvědavá kočička.", "/img/Kocka/Liza001.png", "Hravé kotě zachráněné z ulice.", "Active", 1 },
                    { 7, 7, "Kloubní výživa.", "Oskar miluje spánek na sluníčku.", "/img/Pes/Oskar001.png", "Starší pes hledající klidné dožití.", "Active", 2 },
                    { 8, 8, "Speciální péče.", "Momentálně v karanténě.", "/img/Jine/Kiki001.png", "Roztomilý králíček v léčení.", "Inactive", 4 },
                    { 9, 9, "Krmivo a péče o srst.", "Ráda odpočívá u okna.", "/img/Kocka/Bella001.png", "Klidná kočka se zelenýma očima.", "Active", 2 },
                    { 10, 10, "Kvalitní granule.", "Skvělý pes na zahradu i k rodině.", "/img/Pes/Bary001.png", "Věrný hlídač a společník.", "Active", 2 },
                    { 11, 11, "Základní péče.", "Zvyklá na pobyt v bytě.", "/img/Kocka/Mourka001.png", "Chytrá mourovatá kočka plná života.", "Active", 1 },
                    { 12, 12, "Aktivní trénink a krmivo.", "Učenlivý a poslušný parťák.", "/img/Pes/Rex001.png", "Aktivní pes vyžadující pohyb.", "Active", 2 },
                    { 14, 14, "Krmivo a česání.", "Rád se mazlí a vyhledává lidskou společnost.", "/img/Kocka/Felix001.png", "Černobílý elegantní kocour.", "Active", 2 },
                    { 15, 15, "Krmivo pro mladé psy.", "Rychle se učí základním návykům.", "/img/Pes/Ben001.png", "Mladý kříženec plný hravosti.", "Active", 1 },
                    { 16, 16, "Ovoce a semena.", "Péče v odborné stanici azylu.", "/img/Jine/Rozarka001.png", "Krasavec mezi papoušky.", "Active", 3 },
                    { 17, 17, "Krmivo.", "Miluje vodu, procházky a míčky.", "/img/Pes/Charlie001.png", "Přátelský světlý pes.", "Active", 2 },
                    { 18, 18, "Veterinární péče.", "Hledá klidný domov bez hlučných zvířat.", "/img/Kocka/Micka001.png", "Rozvážná stříbrná kočka.", "Active", 1 },
                    { 20, 20, "Krmivo a vyčesávání.", "Nalezenec, velmi přátelská.", "/img/Kocka/Snehulka001.png", "Čistě bílá kočka.", "Active", 2 },
                    { 21, 21, "Péče o srst a procházky.", "Skvělý společník pro starší lidi.", "/img/Pes/Dasty001.png", "Klidný dlouhosrstý pes.", "Active", 1 },
                    { 22, 22, "Seno, jádro a pastva.", "Potřebuje virtuální adopci pro ustájení.", "/img/Jine/Blesk001.png", "Zachráněný kůň v azylu.", "Active", 3 },
                    { 23, 23, "Krmivo.", "Ráda zkoumá nové prostory.", "/img/Kocka/Astra001.png", "Zvědavá barevná kočka.", "Active", 2 },
                    { 25, 25, "Krmivo.", "Hravá, očkovaná a odčervená.", "/img/Kocka/Lola001.png", "Mladá zrzavá kočička.", "Active", 1 },
                    { 26, 26, "Trénink a kvalitní strava.", "Potřebuje důsledného majitele.", "/img/Pes/Rambo001.png", "Silný a věrný pes.", "Active", 2 }
                });

            migrationBuilder.InsertData(
                table: "Adoption",
                columns: new[] { "Id", "AdoptionRequestId" },
                values: new object[] { 1, 3 });

            migrationBuilder.InsertData(
                table: "AnimalListing",
                columns: new[] { "Id", "AnimalId", "Care", "Description", "Image", "Intro", "ListingStatus", "LocationId" },
                values: new object[,]
                {
                    { 4, 4, "Seno, zelenina a pastva.", "Naše největší svěřenec vyžadující speciální velkoobjemovou péči.", "/img/Jine/Jumbo004.png", "Impozantní a moudrý slon africký.", "Active", 3 },
                    { 13, 13, "Seno a specializované krmivo.", "Zachráněna z nevhodných podmínek.", "/img/Jine/Sisi001.png", "Roztomilý zakrslý králíček.", "Active", 1 },
                    { 19, 19, "Krmivo a pohyb.", "Vhodný do bytu i k domku.", "/img/Pes/Toby001.png", "Malý terriér plný energie.", "Active", 2 },
                    { 24, 24, "Kloubní výživa.", "Hledá někoho, kdo mu dopřeje dospání.", "/img/Pes/Cesar001.png", "Moudrý starý ovčák.", "Active", 2 },
                    { 27, 27, "Krmení a péče.", "Veselý a zpěvavý ptáček z dočasné péče.", "/img/Jine/Pistalka001.png", "Krásná korela.", "Active", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Adoption_AdoptionRequestId",
                table: "Adoption",
                column: "AdoptionRequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdoptionRequest_AnimalId",
                table: "AdoptionRequest",
                column: "AnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_AdoptionRequest_UserId",
                table: "AdoptionRequest",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Animal_BreedId",
                table: "Animal",
                column: "BreedId");

            migrationBuilder.CreateIndex(
                name: "IX_Animal_SpeciesId",
                table: "Animal",
                column: "SpeciesId");

            migrationBuilder.CreateIndex(
                name: "IX_AnimalListing_AnimalId",
                table: "AnimalListing",
                column: "AnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_AnimalListing_LocationId",
                table: "AnimalListing",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Breed_SpeciesId_BreedName",
                table: "Breed",
                columns: new[] { "SpeciesId", "BreedName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessages_UserId",
                table: "ContactMessages",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Donation_PaymentId",
                table: "Donation",
                column: "PaymentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Donation_UserId",
                table: "Donation",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Location_Place",
                table: "Location",
                column: "Place",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Species_SpeciesName",
                table: "Species",
                column: "SpeciesName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Adoption");

            migrationBuilder.DropTable(
                name: "AnimalListing");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.DropTable(
                name: "Donation");

            migrationBuilder.DropTable(
                name: "AdoptionRequest");

            migrationBuilder.DropTable(
                name: "Location");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Payment");

            migrationBuilder.DropTable(
                name: "Animal");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Breed");

            migrationBuilder.DropTable(
                name: "Species");
        }
    }
}
