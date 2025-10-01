using System;
using System.Collections.Generic;

namespace Lab2.Exercises.Sav4
{
    class HouseFiltered
    {
        private List<House> houses;

        public HouseFiltered()
        {
            houses = new List<House>();
        }

        public HouseFiltered(List<House> initialHouses)
        {
            houses = new List<House>();
            foreach (var house in initialHouses)
            {
                houses.Add(house);
            }
        }

        public void Add(House house)
        {
            houses.Add(house);
        }


        public int HousesCount()
        {
            return houses.Count;
        }

        public House GetHouseByIndex(int index)
        {
            if (index < 0 || index >= houses.Count)
                throw new ArgumentOutOfRangeException("Index is out of range.");
            return houses[index];
        }

        public static HouseFiltered FilterHouse(HouseRegister register, int roomsNum, int floorsFrom, int floorsTo, int maxPrice)
        {
            HouseFiltered filteredHouses = new HouseFiltered();

            for (int i = 0; i < register.HousesCount(); i++)
            {
                House house = register.GetHouseByIndex(i);
                if (house.RoomsNum == roomsNum
                    && house.Floor >= floorsFrom && house.Floor <= floorsTo
                    && house.Price <= maxPrice)
                {
                    filteredHouses.Add(house);
                }
            }

            return filteredHouses;
        }

        public void Print()
        {
            if(houses.Count == 0)
            {
                Console.WriteLine("Nėra atrinktų butų pagal jūsų kriterijus.");
                return;
            }
            Console.WriteLine(new string('-', 88));
            Console.WriteLine("| {0,10} | {1,7} | {2,10} | {3,18} | {4,10} | {5,12} |",
                "Laiptinė", "Aukštas", "Butas", "Buto dydis(m2)", "Kambariai", "Telefono nr.");
            Console.WriteLine(new string('-', 88));

            foreach (var house in houses)
            {
                Console.WriteLine("| {0,10} | {1,7} | {2,10} | {3,18} | {4,10} | {5,12} |",
                    house.HouseIndex,
                    house.Floor,
                    house.ApartmentNumber,
                    house.ApartmentSize,
                    house.RoomsNum,
                    house.PhoneNumber);
            }

            Console.WriteLine(new string('-', 88));
        }
    }
}
