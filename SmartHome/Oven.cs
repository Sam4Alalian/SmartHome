using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class Oven : Appliance
    {
        public int MaxTemperature { get; set; }

        public Oven(string brand, string room, int maxTemperature) : base(brand, room)
        {
            MaxTemperature = maxTemperature;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} oven has started heating!");
        }

        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"{Brand} oven has stopped heating!");
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, Max temperature: {MaxTemperature}";
        }

        public override double GetDailyEnergyUsage()
        {
            return 2.5;
        }

        public void PrintHeatingEnergy()
        {
            Console.WriteLine($"{Brand} oven has a daily consumption of 2.5 kWh!");
        }
    }
}
