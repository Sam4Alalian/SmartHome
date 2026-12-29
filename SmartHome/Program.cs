namespace SmartHome
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Washer washer = new Washer("LG", "Laundry room", 8);

            Refrigerator refrigerator = new Refrigerator("Samsung", "Kitchen", 4);

            Oven oven = new Oven("Electrolux", "Kitchen", 250);

            RobotVacuum robotVacuum = new RobotVacuum("Xiaomi", "Living room", 80);

            List<Appliance> devices = new();

            devices.Add(washer);
            devices.Add(refrigerator);
            devices.Add(oven);
            devices.Add(robotVacuum);
            devices.Add(new CoffeeMachine("Moccamaster", "Kitchen", 6));

            RunMorningRoutine(devices);
            ReportAllEnergy(devices);
        }

        static void RunMorningRoutine(List<Appliance> devices)
        {
            foreach(Appliance device in devices)
            {
                device.TurnOn();
                device.TurnOff();
            }
        }

        static void ReportAllEnergy(List<Appliance> devices)
        {
            foreach (Appliance device in devices)
            {
                Console.WriteLine($"{device.GetInfo()}, Energy usage: {device.GetDailyEnergyUsage()} kWh per day");
            }
        }
    }
}
