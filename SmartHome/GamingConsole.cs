using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class GamingConsole : Appliance
    {
        public int StorageGb { get; }

        public GamingConsole(string brand, string room, int storageGb) : base(brand, room)
        {
            StorageGb = storageGb;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} gaming console has started!");
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, Storage: {StorageGb} GB";
        }

        public override double GetDailyEnergyUsage()
        {
            return 1.0;
        }
    }
}
