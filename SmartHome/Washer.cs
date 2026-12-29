using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class Washer : Appliance
    {
        public int CapacityKg { get; }

        public Washer(string brand, string room, int capacityKg) : base(brand, room)
        {
            CapacityKg = capacityKg;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} washer has started!");
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, capacity: {CapacityKg} kg";
        }

        public override double GetDailyEnergyUsage()
        {
            return 1.2;
        }

        public void PrintWashEnergy()
        {
            Console.WriteLine($"{Brand} washer has a daily consumption of 1.2 kWh!");
        }
    }
}
