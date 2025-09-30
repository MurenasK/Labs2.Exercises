using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Lab2.Exercises.Sav4
{
    class HouseRegister
    {
        private List<House> houses;

        public HouseRegister()
        {
            houses = new List<House>();
        }

        public bool Contains(House house)
        {
            return houses.Contains(house);
        }

        public HouseRegister(List<House> Houses)
        {
            houses = new List<House>();
            foreach (House house in Houses)
            {
                this.houses.Add(house);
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
            {
                throw new ArgumentOutOfRangeException("Index is out of range.");
            }
            return houses[index];
        }

        public static HouseRegister ReadHouses(string fileName)
        {
            HouseRegister Houses = new HouseRegister();
            string[] Lines = File.ReadAllLines(fileName, Encoding.UTF8);
            foreach (string line in Lines)
            {
                string[] Values = line.Split(';');
                int apartmentNumber = int.Parse(Values[0]);
                float apartmentSize = float.Parse(Values[1].Replace(',', '.'));
                int roomsNum = int.Parse(Values[2]);
                int price = int.Parse(Values[3]);
                string phoneNumber = Values[4];
                House house = new House(apartmentNumber, apartmentSize, roomsNum, price, phoneNumber);
                if (!Houses.Contains(house))
                {
                    Houses.Add(house);
                }
            }
            return Houses;
        }
    }
}
