using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class Refrigerator
    {
        public string Brand { get; set; }
        public int Temperature { get; set; }

        public Refrigerator(string brand, int temperature)
        {
            Brand = brand;
            Temperature = temperature;
        }

        public void StartCooling()
        {
            Console.WriteLine($"{Brand} refrigerator has started cooling!");
        }

        public void StopCooling()
        {
            Console.WriteLine($"{Brand} refrigerator has stopped cooling!");
        }

        public void PrintCoolingEnergy()
        {
            Console.WriteLine($"{Brand} refrigerator has a daily consumption of 3.6 kWh!");
        }
    }
}
