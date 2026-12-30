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

            GamingConsole gamingConsole = new GamingConsole("PS5", "Bedroom", 10);

            SmartHomeController smartHomeController = new SmartHomeController();

            smartHomeController.AddDevice(washer);
            smartHomeController.AddDevice(refrigerator);
            smartHomeController.AddDevice(oven);
            smartHomeController.AddDevice(robotVacuum);
            smartHomeController.AddDevice(new CoffeeMachine("Moccamaster", "Kitchen", 6));
            smartHomeController.AddDevice(gamingConsole);

            smartHomeController.PrintStatusReport();
            smartHomeController.TurnOnAll();
            smartHomeController.PrintStatusReport();
            Console.WriteLine($"Total daily energy usage: {smartHomeController.GetTotalDailyEnergyUsage():F1} kWh");
            smartHomeController.TurnOffAll();
            smartHomeController.PrintStatusReport();

            smartHomeController.ScheduleAllSchedulableDevices(DateTime.Now.AddHours(2));
        }
    }
}
