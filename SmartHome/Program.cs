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

            List<object> devices = new();

            devices.Add(washer);
            devices.Add(refrigerator);
            devices.Add(oven);
            devices.Add(robotVacuum);
            devices.Add(new CoffeeMachine("Moccamaster", "Kitchen", 6));

            RunMorningRoutine(devices);
            ReportAllEnergy(devices);
        }

        static void RunMorningRoutine(List<object> devices)
        {
            foreach(object device in devices)
            {
                if (device is Washer)
                {
                    Washer washer = (Washer)device;
                    washer.TurnOn();
                    washer.TurnOff();
                }
                else if (device is Refrigerator)
                {
                    Refrigerator refrigerator = (Refrigerator)device;
                    refrigerator.TurnOn();
                    refrigerator.TurnOff();
                }
                else if (device is Oven)
                {
                    Oven oven = (Oven)device;
                    oven.TurnOn();
                    oven.TurnOff();
                }
                else if (device is RobotVacuum)
                {
                    RobotVacuum robotVacuum = (RobotVacuum)device;
                    robotVacuum.TurnOn();
                    robotVacuum.TurnOff();
                }
                else if (device is CoffeeMachine)
                {
                    CoffeeMachine coffeeMachine = (CoffeeMachine)device;
                    coffeeMachine.TurnOn();
                    coffeeMachine.TurnOff();
                }
            }
        }

        static void ReportAllEnergy(List<object> devices)
        {
            foreach (object device in devices)
            {
                if (device is Washer washer)
                {
                    washer.PrintWashEnergy();
                }
                else if (device is Refrigerator)
                {
                    Refrigerator refrigerator = (Refrigerator)device;
                    refrigerator.PrintCoolingEnergy();
                }
                else if (device is Oven)
                {
                    Oven oven = (Oven)device;
                    oven.PrintHeatingEnergy();
                }
                else if (device is RobotVacuum)
                {
                    RobotVacuum robotVacuum = (RobotVacuum)device;
                    robotVacuum.PrintCleaningEnergy();
                }
                else if (device is CoffeeMachine)
                {
                    CoffeeMachine coffeeMachine = (CoffeeMachine)device;
                    coffeeMachine.PrintBrewingEnergy();
                }
            }
        }
    }
}
