using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class CoffeeMachine : Appliance, ISchedulable
    {
        public int CupsPerBrew { get; set; }
        public DateTime? NextRun { get; private set; }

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

        public void Schedule(DateTime time)
        {
            if (time <= DateTime.Now)
            {
                throw new ArgumentOutOfRangeException(nameof(time), "Scheduled time must be in the future.");
            }
            else
            {
                NextRun = time;
                Console.WriteLine($"{time} for {Brand} coffee machine has been assigned as a start time!");
            }
        }
    }
}
