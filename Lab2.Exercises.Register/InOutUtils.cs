using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Lab2.Exercises.Register;

namespace Lab1.Exercises
{
    static class InOutUtils
    {
        public static List<Dog> ReadDogs(string fileName)
        {
            List<Dog> Dogs = new List<Dog>();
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
                Dogs.Add(dog);
            }
            return Dogs;
        }

        public static void PrintDogs(List<Dog> Dogs)
        {
            Console.WriteLine(new string('-', 74));
            Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-12} | {4,-8} |",
           "Reg.Nr.", "Vardas", "Veislė", "Gimimo data", "Lytis");
            Console.WriteLine(new string('-', 74));
            foreach (Dog dog in Dogs)
            {
                Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-12:yyyy-MM-dd} | {4,-8} |",
               dog.ID, dog.Name, dog.Breed, dog.BirthDate, dog.Gender);
            }
            Console.WriteLine(new string('-', 74));
        }

        public static void PrintBreeds(List<string> Breeds)
        {
            foreach (string breed in Breeds)
            {
                Console.WriteLine(breed);
            }
        }

        public static void PrintDogsToCSVFile(string fileName, List<Dog> Dogs)
        {
            string[] lines = new string[Dogs.Count + 1];
            lines[0] = String.Format("{0};{1};{2};{3};{4}",
                "Reg.Nr.", "Vardas", "Veislė", "Gimimo data", "Lytis");
            for (int i = 0; i < Dogs.Count; i++)
            {
                lines[i + 1] = String.Format("{0};{1};{2};{3};{4}",
                Dogs[i].ID, Dogs[i].Name, Dogs[i].Breed, Dogs[i].BirthDate, Dogs[i].Gender);
            }

            File.WriteAllLines(fileName, lines, Encoding.UTF8);

        }

        public static DogsRegister ReadDogies(string fileName)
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
                Enum.TryParse(Values[4], out gender);
                Dog dog = new Dog(id, name, breed, birthDate, gender);
                Dogs.Add(dog);
            }
            return Dogs;
        }

        public static void PrintDogies(Dog indexedDog)
        {
            if(indexedDog != null)
            {
                Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-12} | {4,-8} |",
                    "Reg.Nr.", "Vardas", "Veislė", "Gimimo data", "Lytis");
                Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-12:yyyy-MM-dd} | {4,-8} |",
                   indexedDog.ID, indexedDog.Name, indexedDog.Breed, indexedDog.BirthDate, indexedDog.Gender);
            }
            else
            {
                Console.WriteLine("Neteisingas šuns indeksas");
            }
        }

        public static void PrintToConsole(DogsRegister register)
        {
            Console.WriteLine(new string('-', 74));
            Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-12} | {4,-8} |",
           "Reg.Nr.", "Vardas", "Veislė", "Gimimo data", "Lytis");
            Console.WriteLine(new string('-', 74));
            for (int i = 0; i < register.DogsCount(); i++)
            {
                Dog dog = register.GetDogByIndex(i + 1);
                if (dog != null)
                {
                    Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-12:yyyy-MM-dd} | {4,-8} |",
                                  dog.ID, dog.Name, dog.Breed, dog.BirthDate, dog.Gender);
                }
            }
            Console.WriteLine(new string('-', 74));
        }
        public static List<Vaccination> ReadVaccinations(string fileName)
        {
            List<Vaccination> Vaccinations = new List<Vaccination>();
            string[] Lines = File.ReadAllLines(fileName, Encoding.UTF8);
            foreach (string line in Lines)
            {
                string[] Values = line.Split(';');
                int id = int.Parse(Values[0]);
                DateTime vaccinationDate = DateTime.Parse(Values[1]);
                Vaccination vaccination = new Vaccination(id, vaccinationDate);
                Vaccinations.Add(vaccination);
            }
            return Vaccinations;
        }

        public static void PrintNoVaccinationDogs(DogsRegister register)
        {
            List<Dog> NoVaccinationDogs = register.FindDogsRequiringVaccination();
            if (NoVaccinationDogs.Count > 0)
            {
                Console.WriteLine("Šunys, kuriems reikia skiepo:");
                PrintDogs(NoVaccinationDogs);
            }
            else
            {
                Console.WriteLine("Visi šunys yra paskiepyti");
            }
        }
        public static void PrintToConsoleVacc(DogsRegister register)
        {
            Console.WriteLine(new string('-', 89));
            Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-12} | {4,-8} | {5,-12} |",
           "Reg.Nr.", "Vardas", "Veislė", "Gimimo data", "Lytis", "Vakcina");
            Console.WriteLine(new string('-', 89));
            for (int i = 0; i < register.DogsCount(); i++)
            {
                Dog dog = register.GetDogByIndex(i + 1);
                if (dog != null)
                {
                    if (dog.LastVaccinationDate == DateTime.MinValue)
                    {
                        Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-12:yyyy-MM-dd} | {4,-8} | {5,-12} |",
                                  dog.ID, dog.Name, dog.Breed, dog.BirthDate, dog.Gender, "Nerasta");
                    }
                    else
                    {
                        Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-12:yyyy-MM-dd} | {4,-8} | {5,-12:yyyy-MM-dd} |",
                                  dog.ID, dog.Name, dog.Breed, dog.BirthDate, dog.Gender, dog.LastVaccinationDate);
                    }
                }
            }
            Console.WriteLine(new string('-', 89));
        }
    }
}
