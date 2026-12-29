using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class Oven
    {
        public string Brand { get; set; }
        public int MaxTemperature { get; set; }

        public Oven(string brand, int maxTemperature)
        {
            Brand = brand;
            MaxTemperature = maxTemperature;
        }

        public void StartHeating()
        {
            Console.WriteLine($"{Brand} oven has started heating!");
        }

        public void StopHeating()
        {
            Console.WriteLine($"{Brand} oven has stopped heating!");
        }

        public void PrintHeatingEnergy()
        {
            Console.WriteLine($"{Brand} oven has a daily consumption of 2.5 kWh!");
        }
    }
}
