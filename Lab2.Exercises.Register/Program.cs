using Lab2.Exercises.Register;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Exercises.Register
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Dog> allDogs = InOutUtils.ReadDogs(@"Dogs.csv");
            DogsRegister register = DogsRegister.ReadDogs(@"Dogs.csv");
            Console.WriteLine("Registro informacija:");
            InOutUtils.PrintDogs(allDogs);
            Console.WriteLine("Iš viso šunų: {0}", allDogs.Count);
            Console.WriteLine();
            Dog oldest = register.FindOldestDog();
            Console.WriteLine("Seniausias šuo");
            Console.WriteLine("Vardas: {0}, Veislė: {1}, Amžius: {2}",
             oldest.Name, oldest.Breed, oldest.CalculateAge());
            Console.WriteLine();
            Console.WriteLine("Kokios veislės šunis atrinkti?");
             string selectedBreed = Console.ReadLine();
            List<Dog> FilteredByBreed = register.FilterByBreed(selectedBreed);
            InOutUtils.PrintDogs(FilteredByBreed);
            string fileName = selectedBreed + ".csv";
            InOutUtils.PrintDogsToCSVFile(fileName, FilteredByBreed);
            Console.WriteLine("Iš viso šunų: {0}", register.DogsCount());
            Console.WriteLine("Patinų: {0}", register.CountByGender(Gender.Male));
            Console.WriteLine("Patelių: {0}", register.CountByGender(Gender.Female));
            Console.WriteLine("Įvesktie skaičių šuns apie kurį norite gauti informacija");
            int index = int.Parse(Console.ReadLine());
            Dog indexedDog = register.GetDogByIndex(index);
            InOutUtils.PrintDogies(indexedDog);
            InOutUtils.PrintToConsole(register);
            List<Vaccination> VaccinationsData = InOutUtils.ReadVaccinations(@"Vaccinations.csv");
            register.UpdateVaccinationsInfo(VaccinationsData);
            InOutUtils.PrintNoVaccinationDogs(register);
            Console.WriteLine("Šunų vakcinų duomenys:");
            InOutUtils.PrintToConsoleVacc(register);
        }
    }
}
