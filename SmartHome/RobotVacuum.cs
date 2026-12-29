using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class RobotVacuum
    {
        public string Brand { get; set; }
        public int BatteryLevel { get; set; }

        public RobotVacuum(string brand, int batteryLevel)
        {
            Brand = brand;
            BatteryLevel = batteryLevel;
        }

        public void StartCleaning()
        {
            Console.WriteLine($"{Brand} vacuum has started cleaning!");
        }

        public void StopCleaning()
        {
            Console.WriteLine($"{Brand} vacuum has stopped cleaning!");
        }

        public void PrintCleaningEnergy()
        {
            Console.WriteLine($"{Brand} vacuum has a daily consumption of 0.4 kWh!");
        }
    }
}
