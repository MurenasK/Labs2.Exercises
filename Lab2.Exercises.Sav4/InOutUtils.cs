using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2.Exercises.Sav4
{
    class InOutUtils
    {
        public static void PrintHouses(HouseRegister register)
        {
            Console.WriteLine(new string('-', 74));
            Console.WriteLine("| {0,10} | {1,14} | {2,9} | {3,10} | {4,15} |",
            "Butas", "Buto dydis(m2)", "Kambariai", "Kaina", "Telefono nr.");
            Console.WriteLine(new string('-', 74));
            for(int i = 0; i < register.HousesCount(); i++)
            {
                House house = register.GetHouseByIndex(i);
                Console.WriteLine("| {0,10} | {1,14} | {2,9} | {3,10} | {4,15} |",
                house.ApartmentNumber, house.ApartmentSize, house.RoomsNum, house.Price, house.PhoneNumber);
            }
            Console.WriteLine(new string('-', 74));
        }

    }
}
