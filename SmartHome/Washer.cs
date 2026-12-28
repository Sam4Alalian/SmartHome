using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class Washer
    {
        public string Brand { get; set; }
        public int CapacityKg { get; set; }

        public Washer(string brand, int capacityKg)
        {
            Brand = brand;
            CapacityKg = capacityKg;
        }

        public void StartWash()
        {
            Console.WriteLine($"{Brand} washer has started!");
        }

        public void StopWash()
        {
            Console.WriteLine($"{Brand} washer has stopped!");
        }

        public void PrintWashEnergy()
        {
            Console.WriteLine($"{Brand} washer has a daily consumption of 1.2 kWh!");
        }

    }
}
