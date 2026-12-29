using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class CoffeeMachine
    {
        public string Brand { get; set; }
        public int CupsPerBrew { get; set; }

        public CoffeeMachine(string brand, int cupsPerBrew)
        {
            Brand = brand;
            CupsPerBrew = cupsPerBrew;
        }

        public void StartBrewing()
        {
            Console.WriteLine($"{Brand} coffee machine has started!");
        }

        public void StopBrewing()
        {
            Console.WriteLine($"{Brand} coffee machine has stopped!");
        }

        public void PrintBrewingEnergy()
        {
            Console.WriteLine($"{Brand} coffee machine has a daily consumption of 0.3 kWh!");
        }
    }
}
