using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Infrastructure.Database.Seeding
{
    internal class AnimalListingInit
    {
        public IList<AnimalListing> GetAnimalListing1()
        {
            IList<AnimalListing> listings = new List<AnimalListing>();

            listings.Add(new AnimalListing
            {
                Id = 1, // Mína
                ListingStatus = ListingStatus.Active,
                Description = "Do péče HERVAS se dostala po náročné rekonvalescenci.",
                Image = "/img/Kocka/Mina001.png",
                Care = "Krmivo a léčba.",
                Intro = "Mína je klidná kočka, která potřebuje bezpečí a péči.",
                AnimalId = 1,
                LocationId = 1 // Dočasná péče HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 2, // Max
                ListingStatus = ListingStatus.Active,
                Description = "Užívá si klidné stárnutí a procházky.",
                Image = "/img/Pes/Max001.png",
                Care = "Veterinární kontroly a léky.",
                Intro = "Přátelský pes, který má rád lidi.",
                AnimalId = 2,
                LocationId = 1 // Dočasná péče HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 3, // Karim
                ListingStatus = ListingStatus.Active,
                Description = "Získal bezpečný domov v našem areálu.",
                Image = "/img/Jine/Karim003.png",
                Care = "Krmení a údržba voliéry.",
                Intro = "Klidný papoušek vyžadující speciální péči.",
                AnimalId = 3,
                LocationId = 3 // Záchranný areál HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 4, // Jumbo
                ListingStatus = ListingStatus.Active,
                Description = "Naše největší svěřenec vyžadující speciální velkoobjemovou péči.",
                Image = "/img/Jine/Jumbo004.png",
                Care = "Seno, zelenina a pastva.",
                Intro = "Impozantní a moudrý slon africký.",
                AnimalId = 4,
                LocationId = 3 // Záchranný areál HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 5, // Sahib
                ListingStatus = ListingStatus.Active,
                Description = "Zvyklý na venkovní ustájení.",
                Image = "/img/Jine/Sahib005.png",
                Care = "Seno, jádro a pastva.",
                Intro = "Klidný pouštní velbloud.",
                AnimalId = 5,
                LocationId = 3 // Záchranný areál HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 6, // Líza
                ListingStatus = ListingStatus.Active,
                Description = "Velmi mazlivá a zvědavá kočička.",
                Image = "/img/Kocka/Liza001.png",
                Care = "Očkování a krmivo.",
                Intro = "Hravé kotě zachráněné z ulice.",
                AnimalId = 6,
                LocationId = 1 // Dočasná péče HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 7, // Oskar
                ListingStatus = ListingStatus.Active,
                Description = "Oskar miluje spánek na sluníčku.",
                Image = "/img/Pes/Oskar001.png",
                Care = "Kloubní výživa.",
                Intro = "Starší pes hledající klidné dožití.",
                AnimalId = 7,
                LocationId = 2 // Azyl HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 8, // Kiki
                ListingStatus = ListingStatus.Inactive,
                Description = "Momentálně v karanténě.",
                Image = "/img/Jine/Kiki001.png",
                Care = "Speciální péče.",
                Intro = "Roztomilý králíček v léčení.",
                AnimalId = 8,
                LocationId = 4 // Veterinární stanice
            });

            listings.Add(new AnimalListing
            {
                Id = 9, // Bella
                ListingStatus = ListingStatus.Active,
                Description = "Ráda odpočívá u okna.",
                Image = "/img/Kocka/Bella001.png",
                Care = "Krmivo a péče o srst.",
                Intro = "Klidná kočka se zelenýma očima.",
                AnimalId = 9,
                LocationId = 2 // Azyl HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 10, // Bary
                ListingStatus = ListingStatus.Active,
                Description = "Skvělý pes na zahradu i k rodině.",
                Image = "/img/Pes/Bary001.png",
                Care = "Kvalitní granule.",
                Intro = "Věrný hlídač a společník.",
                AnimalId = 10,
                LocationId = 2 // Azyl HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 11, // Mourka
                ListingStatus = ListingStatus.Active,
                Description = "Zvyklá na pobyt v bytě.",
                Image = "/img/Kocka/Mourka001.png",
                Care = "Základní péče.",
                Intro = "Chytrá mourovatá kočka plná života.",
                AnimalId = 11,
                LocationId = 1 // Dočasná péče HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 12, // Rex
                ListingStatus = ListingStatus.Active,
                Description = "Učenlivý a poslušný parťák.",
                Image = "/img/Pes/Rex001.png",
                Care = "Aktivní trénink a krmivo.",
                Intro = "Aktivní pes vyžadující pohyb.",
                AnimalId = 12,
                LocationId = 2 // Azyl HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 13, // Sisi
                ListingStatus = ListingStatus.Active,
                Description = "Zachráněna z nevhodných podmínek.",
                Image = "/img/Jine/Sisi001.png",
                Care = "Seno a specializované krmivo.",
                Intro = "Roztomilý zakrslý králíček.",
                AnimalId = 13,
                LocationId = 1 // Dočasná péče HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 14, // Felix
                ListingStatus = ListingStatus.Active,
                Description = "Rád se mazlí a vyhledává lidskou společnost.",
                Image = "/img/Kocka/Felix001.png",
                Care = "Krmivo a česání.",
                Intro = "Černobílý elegantní kocour.",
                AnimalId = 14,
                LocationId = 2 // Azyl HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 15, // Ben
                ListingStatus = ListingStatus.Active,
                Description = "Rychle se učí základním návykům.",
                Image = "/img/Pes/Ben001.png",
                Care = "Krmivo pro mladé psy.",
                Intro = "Mladý kříženec plný hravosti.",
                AnimalId = 15,
                LocationId = 1 // Dočasná péče HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 16, // Rozárka
                ListingStatus = ListingStatus.Active,
                Description = "Péče v odborné stanici azylu.",
                Image = "/img/Jine/Rozarka001.png",
                Care = "Ovoce a semena.",
                Intro = "Krasavec mezi papoušky.",
                AnimalId = 16,
                LocationId = 3 // Záchranný areál HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 17, // Charlie
                ListingStatus = ListingStatus.Active,
                Description = "Miluje vodu, procházky a míčky.",
                Image = "/img/Pes/Charlie001.png",
                Care = "Krmivo.",
                Intro = "Přátelský světlý pes.",
                AnimalId = 17,
                LocationId = 2 // Azyl HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 18, // Micka
                ListingStatus = ListingStatus.Active,
                Description = "Hledá klidný domov bez hlučných zvířat.",
                Image = "/img/Kocka/Micka001.png",
                Care = "Veterinární péče.",
                Intro = "Rozvážná stříbrná kočka.",
                AnimalId = 18,
                LocationId = 1 // Dočasná péče HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 19, // Toby
                ListingStatus = ListingStatus.Active,
                Description = "Vhodný do bytu i k domku.",
                Image = "/img/Pes/Toby001.png",
                Care = "Krmivo a pohyb.",
                Intro = "Malý terriér plný energie.",
                AnimalId = 19,
                LocationId = 2 // Azyl HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 20, // Sněhulka
                ListingStatus = ListingStatus.Active,
                Description = "Nalezenec, velmi přátelská.",
                Image = "/img/Kocka/Snehulka001.png",
                Care = "Krmivo a vyčesávání.",
                Intro = "Čistě bílá kočka.",
                AnimalId = 20,
                LocationId = 2 // Azyl HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 21, // Dasty
                ListingStatus = ListingStatus.Active,
                Description = "Skvělý společník pro starší lidi.",
                Image = "/img/Pes/Dasty001.png",
                Care = "Péče o srst a procházky.",
                Intro = "Klidný dlouhosrstý pes.",
                AnimalId = 21,
                LocationId = 1 // Dočasná péče HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 22, // Blesk
                ListingStatus = ListingStatus.Active,
                Description = "Potřebuje virtuální adopci pro ustájení.",
                Image = "/img/Jine/Blesk001.png",
                Care = "Seno, jádro a pastva.",
                Intro = "Zachráněný kůň v azylu.",
                AnimalId = 22,
                LocationId = 3 // Záchranný areál HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 23, // Astra
                ListingStatus = ListingStatus.Active,
                Description = "Ráda zkoumá nové prostory.",
                Image = "/img/Kocka/Astra001.png",
                Care = "Krmivo.",
                Intro = "Zvědavá barevná kočka.",
                AnimalId = 23,
                LocationId = 2 // Azyl HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 24, // César
                ListingStatus = ListingStatus.Active,
                Description = "Hledá někoho, kdo mu dopřeje dospání.",
                Image = "/img/Pes/Cesar001.png",
                Care = "Kloubní výživa.",
                Intro = "Moudrý starý ovčák.",
                AnimalId = 24,
                LocationId = 2 // Azyl HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 25, // Lola
                ListingStatus = ListingStatus.Active,
                Description = "Hravá, očkovaná a odčervená.",
                Image = "/img/Kocka/Lola001.png",
                Care = "Krmivo.",
                Intro = "Mladá zrzavá kočička.",
                AnimalId = 25,
                LocationId = 1 // Dočasná péče HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 26, // Rambo
                ListingStatus = ListingStatus.Active,
                Description = "Potřebuje důsledného majitele.",
                Image = "/img/Pes/Rambo001.png",
                Care = "Trénink a kvalitní strava.",
                Intro = "Silný a věrný pes.",
                AnimalId = 26,
                LocationId = 2 // Azyl HERVAS
            });

            listings.Add(new AnimalListing
            {
                Id = 27, // Píšťalka
                ListingStatus = ListingStatus.Active,
                Description = "Veselý a zpěvavý ptáček z dočasné péče.",
                Image = "/img/Jine/Pistalka001.png",
                Care = "Krmení a péče.",
                Intro = "Krásná korela.",
                AnimalId = 27,
                LocationId = 1 // Dočasná péče HERVAS
            });

            return listings;
        }
    }
}
