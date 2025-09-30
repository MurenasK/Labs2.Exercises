using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2.Exercises.Sav4
{
    class House
    {
        public int ApartmentNumber { get; set; }
        public float ApartmentSize { get; set; }
        public int RoomsNum { get; set; }
        public int Price { get; set; }
        public string PhoneNumber { get; set; }

        public House (int apartmentNumber, float apartmentSize, int roomsNum, int price, string phoneNumber)
        {
            this.ApartmentNumber = apartmentNumber;
            this.ApartmentSize = apartmentSize;
            this.RoomsNum = roomsNum;
            this.Price = price;
            this.PhoneNumber = phoneNumber;
        }
    }
}
