using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class Refrigerator : Appliance
    {
        public int Temperature { get; set; }

        public Refrigerator(string brand, string room, int temperature) : base(brand, room)
        {
            Temperature = temperature;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} refrigerator has started cooling!");
        }

        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"{Brand} refrigerator has stopped cooling!");
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, Temperature: {Temperature}";
        }

        public override double GetDailyEnergyUsage()
        {
            return 3.6;
        }

        public void PrintCoolingEnergy()
        {
            Console.WriteLine($"{Brand} refrigerator has a daily consumption of 3.6 kWh!");
        }
    }
}
