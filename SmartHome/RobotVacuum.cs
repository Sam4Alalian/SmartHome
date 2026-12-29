using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class RobotVacuum : Appliance
    {
        public int BatteryLevel { get; set; }

        public RobotVacuum(string brand, string room, int batteryLevel) : base(brand, room)
        {
            BatteryLevel = batteryLevel;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} vacuum has started cleaning!");
        }

        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"{Brand} vacuum has stopped cleaning!");
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, Battery level: {BatteryLevel}%";
        }

        public override double GetDailyEnergyUsage()
        {
            return 0.4;
        }


        public void PrintCleaningEnergy()
        {
            Console.WriteLine($"{Brand} vacuum has a daily consumption of 0.4 kWh!");
        }
    }
}
