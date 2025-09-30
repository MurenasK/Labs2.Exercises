using System;

namespace Lab2.Exercises.Sav4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HouseRegister register = HouseRegister.ReadHouses(@"butai.csv");
            Console.WriteLine("All houses:");
            InOutUtils.PrintHouses(register);
            Console.WriteLine("\nĮveskite kambarių sk.:");
            int roomsNum = int.Parse(Console.ReadLine());
            Console.WriteLine("Įveskite filtrą pagal aukštus:");
            Console.Write("Nuo: ");
            int floorsNum = int.Parse(Console.ReadLine());
            Console.Write("Iki: ");
            int floorsNum2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Įveskite maksimalią pasirinktą kainą:");
            int maxPrice = int.Parse(Console.ReadLine());
            HouseFiltered filtered = HouseFiltered.FilterHouse(register, roomsNum, floorsNum, floorsNum2, maxPrice);
            Console.WriteLine("\nAtrinkti butai pagal jūsų kriterijus:");
            filtered.Print();
            Console.WriteLine("\nSpauskite Enter, kad išeitumėte...");
            Console.ReadLine();
        }
    }
}
