using Lab1.Exercises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Lab2.Exercises.Register
{
    class DogsRegister
    {
        private List<Dog> AllDogs;

        public DogsRegister()
        {
            AllDogs = new List<Dog>();
        }

        public bool Contains(Dog dog)
        {
            return AllDogs.Contains(dog);
        }

        public static DogsRegister ReadDogs(string fileName)
        {
            DogsRegister Dogs = new DogsRegister();
            string[] Lines = File.ReadAllLines(fileName, Encoding.UTF8);
            foreach (string line in Lines)
            {
                string[] Values = line.Split(';');
                int id = int.Parse(Values[0]);
                string name = Values[1];
                string breed = Values[2];
                DateTime birthDate = DateTime.Parse(Values[3]);
                Gender gender;
                Enum.TryParse(Values[4], out gender); //tries to convert value to enum
                Dog dog = new Dog(id, name, breed, birthDate, gender);
                if (!Dogs.Contains(dog))
                {
                    Dogs.Add(dog);
                }
            }
            return Dogs;
        }


        public DogsRegister(List<Dog> Dogs)
        {
            AllDogs = new List<Dog>();
            foreach (Dog dog in Dogs)
            {
                this.AllDogs.Add(dog);
            }
        }

        public void Add(Dog dog)
        {
            AllDogs.Add(dog);
        }

        public int DogsCount()
        {
            return this.AllDogs.Count;
        }

        public int CountByGender(Gender gender)
        {
            return this.AllDogs.Count(dog => dog.Gender == gender);
        }

        public List<string> FindBreeds()
        {
            List<string> Breeds = new List<string>();
            foreach (Dog dog in this.AllDogs)
            {
                string breed = dog.Breed;
                if (!Breeds.Contains(breed))
                {
                    Breeds.Add(breed);
                }
            }
            return Breeds;
        }

        public List<Dog> FilterByBreed(string breed)
        {
            List<Dog> Filtered = new List<Dog>();
            foreach (Dog dog in this.AllDogs)
            {
                if (dog.Breed.Equals(breed))
                {
                    Filtered.Add(dog);
                }
            }
            return Filtered;
        }

        public Dog GetDogByIndex(int index)
        {
            index -= 1;
            if (index >= 0 && index < AllDogs.Count)
            {
                return AllDogs[index];
            }
            else
            {
                return null;
            }
        }

        public Dog FindOldestDog()
        {
            return this.FindOldestDog(this.AllDogs);
        }

        public Dog FindOldestDog(string breed)
        {
            List<Dog> Filtered = this.FilterByBreed(breed);
            return this.FindOldestDog(Filtered);
        }

        private Dog FindOldestDog(List<Dog> Dogs)
        {
            if (Dogs.Count == 0)
            {
                return null;
            }
            Dog OldestDog = Dogs[0];
            foreach (Dog dog in Dogs)
            {
                if (dog.CalculateAge() > OldestDog.CalculateAge())
                {
                    OldestDog = dog;
                }
            }
            return OldestDog;
        }
        
        private Dog FindDogByID(int ID)
        {
            foreach (Dog dog in this.AllDogs)
            {
                if (dog.ID == ID)
                {
                    return dog;
                }
            }
            return null;
        }

        public void UpdateVaccinationsInfo(List<Vaccination> Vaccinations)
        {
            foreach (Vaccination vaccination in Vaccinations)
            {
                Dog dog = this.FindDogByID(vaccination.DogID);
                if(dog == null)
                {
                    Console.WriteLine("Šuns su ID {0} nėra registre, todėl negalima atnaujinti skiepijimo informacijos.", vaccination.DogID);
                }
                else if (vaccination > dog.LastVaccinationDate)
                {
                    dog.LastVaccinationDate = vaccination.Date;
                }
            }
        }

        public List<Dog> FindDogsRequiringVaccination()
        {
            List<Dog> NoVaccinationDogs = new List<Dog>();
            foreach (Dog dog in this.AllDogs)
            {
                if (dog.RequiresVaccination())
                {
                    NoVaccinationDogs.Add(dog);
                }
            }
            return NoVaccinationDogs;
        }
    }
}
