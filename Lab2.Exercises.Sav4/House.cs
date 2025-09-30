using System;

namespace Lab2.Exercises.Sav4
{
    class House
    {
        public int ApartmentNumber { get; set; }
        public float ApartmentSize { get; set; }
        public int RoomsNum { get; set; }
        public int Price { get; set; }
        public string PhoneNumber { get; set; }

        public int HouseIndex => (ApartmentNumber - 1) / 27 + 1;       // 27 apartments per house
        public int Floor => ((ApartmentNumber - 1) % 27) / 3 + 1;      // 3 apartments per floor
        public House(int apartmentNumber, float apartmentSize, int roomsNum, int price, string phoneNumber)
        {
            ApartmentNumber = apartmentNumber;
            ApartmentSize = apartmentSize;
            RoomsNum = roomsNum;
            Price = price;
            PhoneNumber = phoneNumber;
        }

    }
}
