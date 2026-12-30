using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class RobotVacuum : Appliance, ISchedulable
    {
        public int BatteryLevel { get; set; }
        public DateTime? NextRun { get; private set; }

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

        public void Schedule(DateTime time)
        {
            if (time <= DateTime.Now)
            {
                throw new ArgumentOutOfRangeException(nameof(time), "Scheduled time must be in the future.");
            }
            else
            {
                NextRun = time;
                Console.WriteLine($"{time} for {Brand} vacuum has been assigned as a start time!");
            }
        }
    }
}
