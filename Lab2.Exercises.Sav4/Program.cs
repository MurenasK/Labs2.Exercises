using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2.Exercises.Sav4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HouseRegister register = HouseRegister.ReadHouses(@"butai.csv");
            InOutUtils.PrintHouses(register);
            //Console.WriteLine("Įveskite kambarių sk.:");
            //int roomsNum = int.Parse(Console.ReadLine());
            //Console.WriteLine("Įveskite trap kurių aukštų: ");
            //Console.Write("Nuo: ");
            //int floorsNum = int.Parse(Console.ReadLine());
            //Console.Write(" Iki: ");
            //int floorsNum2 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Įveskite maksimalią pasirinktą kainą: ");
            //int maxPrice = int.Parse(Console.ReadLine());
        }
    }
}
