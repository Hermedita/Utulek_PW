using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Infrastructure.Database.Seeding
{
    internal class AnimalInit
    {
        public IList<Animal> GetAnimal1()
        {
            IList<Animal> animals = new List<Animal>();

            animals.Add(new Animal
            {
                Id = 1, // Mína
                Name = "Mína",
                Type = "Kočka",
                Age = 7,
                Gender = GenderEnum.Samice,
                SpeciesId = 1, // Kočka
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 2, // Max
                Name = "Max",
                Type = "Pes",
                Age = 9,
                Gender = GenderEnum.Samec,
                SpeciesId = 2, // Pes
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 3, // Karim
                Name = "Karim",
                Type = "Jine",
                Age = 12,
                Gender = GenderEnum.Samec,
                SpeciesId = 3, // Papoušek
                Adoptable = false
            });

            animals.Add(new Animal
            {
                Id = 4, // Jumbo
                Name = "Jumbo",
                Type = "Jine",
                Age = 15,
                Gender = GenderEnum.Samec,
                SpeciesId = 4, // Slon
                BreedId = 4,
                Adoptable = false
            });

            animals.Add(new Animal
            {
                Id = 5, // Sahib
                Name = "Sahib",
                Type = "Jine",
                Age = 8,
                Gender = GenderEnum.Samec,
                SpeciesId = 5, // Velbloud
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 6, // Líza
                Name = "Líza",
                Type = "Kočka",
                Age = 1,
                Gender = GenderEnum.Samice,
                SpeciesId = 1, // Kočka
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 7, // Oskar
                Name = "Oskar",
                Type = "Pes",
                Age = 11,
                Gender = GenderEnum.Samec,
                SpeciesId = 2, // Pes
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 8, // Kiki
                Name = "Kiki",
                Type = "Jine",
                Age = 3,
                Gender = GenderEnum.Samice,
                SpeciesId = 6, // Králík
                Adoptable = false
            });

            animals.Add(new Animal
            {
                Id = 9, // Bella
                Name = "Bella",
                Type = "Kočka",
                Age = 5,
                Gender = GenderEnum.Samice,
                SpeciesId = 1, // Kočka
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 10, // Bary
                Name = "Bary",
                Type = "Pes",
                Age = 4,
                Gender = GenderEnum.Samec,
                SpeciesId = 2, // Pes
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 11, // Mourka
                Name = "Mourka",
                Type = "Kočka",
                Age = 3,
                Gender = GenderEnum.Samice,
                SpeciesId = 1, // Kočka
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 12, // Rex
                Name = "Rex",
                Type = "Pes",
                Age = 8,
                Gender = GenderEnum.Samec,
                SpeciesId = 2, // Pes
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 13, // Sisi
                Name = "Sisi",
                Type = "Jine",
                Age = 2,
                Gender = GenderEnum.Samice,
                SpeciesId = 6, // Králík
                BreedId = 5,
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 14, // Felix
                Name = "Felix",
                Type = "Kočka",
                Age = 6,
                Gender = GenderEnum.Samec,
                SpeciesId = 1, // Kočka
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 15, // Ben
                Name = "Ben",
                Type = "Pes",
                Age = 1,
                Gender = GenderEnum.Samec,
                SpeciesId = 2, // Pes
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 16, // Rozárka
                Name = "Rozárka",
                Type = "Jine",
                Age = 5,
                Gender = GenderEnum.Samice,
                SpeciesId = 3, // Papoušek
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 17, // Charlie
                Name = "Charlie",
                Type = "Pes",
                Age = 5,
                Gender = GenderEnum.Samec,
                SpeciesId = 2, // Pes
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 18, // Micka
                Name = "Micka",
                Type = "Kočka",
                Age = 8,
                Gender = GenderEnum.Samice,
                SpeciesId = 1, // Kočka
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 19, // Toby
                Name = "Toby",
                Type = "Pes",
                Age = 3,
                Gender = GenderEnum.Samec,
                SpeciesId = 2, // Pes
                BreedId = 1,
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 20, // Sněhulka
                Name = "Sněhulka",
                Type = "Kočka",
                Age = 2,
                Gender = GenderEnum.Samice,
                SpeciesId = 1, // Kočka
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 21, // Dasty
                Name = "Dasty",
                Type = "Pes",
                Age = 7,
                Gender = GenderEnum.Samec,
                SpeciesId = 2, // Pes
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 22, // Blesk
                Name = "Blesk",
                Type = "Jine",
                Age = 4,
                Gender = GenderEnum.Samec,
                SpeciesId = 7, // Kůň
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 23, // Astra
                Name = "Astra",
                Type = "Kočka",
                Age = 4,
                Gender = GenderEnum.Samice,
                SpeciesId = 1, // Kočka
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 24, // César
                Name = "César",
                Type = "Pes",
                Age = 10,
                Gender = GenderEnum.Samec,
                SpeciesId = 2, // Pes
                BreedId = 2,
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 25, // Lola
                Name = "Lola",
                Type = "Kočka",
                Age = 1,
                Gender = GenderEnum.Samice,
                SpeciesId = 1, // Kočka
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 26, // Rambo
                Name = "Rambo",
                Type = "Pes",
                Age = 5,
                Gender = GenderEnum.Samec,
                SpeciesId = 2, // Pes
                Adoptable = true
            });

            animals.Add(new Animal
            {
                Id = 27, // Píšťalka
                Name = "Píšťalka",
                Type = "Jine",
                Age = 3,
                Gender = GenderEnum.Samice,
                SpeciesId = 3, // Papoušek
                BreedId = 3,
                Adoptable = true
            });

            return animals;
        }
    }
}
