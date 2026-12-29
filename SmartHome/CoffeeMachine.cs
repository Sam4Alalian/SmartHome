using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class CoffeeMachine : Appliance
    {
        public int CupsPerBrew { get; set; }

        public CoffeeMachine(string brand, string room, int cupsPerBrew) : base(brand, room)
        {
            CupsPerBrew = cupsPerBrew;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} coffee machine has started!");
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, Cups per brew: {CupsPerBrew}";
        }

        public override double GetDailyEnergyUsage()
        {
            return 0.3;
        }


        public void PrintBrewingEnergy()
        {
            Console.WriteLine($"{Brand} coffee machine has a daily consumption of 0.3 kWh!");
        }
    }
}
