using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class Washer : Appliance, ISchedulable
    {
        public int CapacityKg { get; }
        public DateTime? NextRun { get; private set; }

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

        public void Schedule(DateTime time)
        {
            if (time <= DateTime.Now)
            {
                throw new ArgumentOutOfRangeException(nameof(time), "Scheduled time must be in the future.");
            }
            else
            {
                NextRun = time;
                Console.WriteLine($"{time} for {Brand} washer has been assigned as a start time!");
            }
        }
    }
}
