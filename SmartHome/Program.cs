namespace SmartHome
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Washer washer = new Washer("LG", 8);

            Refrigerator refrigerator = new Refrigerator("Samsung", 4);

            Oven oven = new Oven("Electrolux", 250);

            RobotVacuum robotVacuum = new RobotVacuum("Xiaomi", 80);

            List<object> devices = new();

            devices.Add(washer);
            devices.Add(refrigerator);
            devices.Add(oven);
            devices.Add(robotVacuum);
            devices.Add(new CoffeeMachine("Moccamaster", 6));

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
                    washer.StartWash();
                    washer.StopWash();
                }
                else if (device is Refrigerator)
                {
                    Refrigerator refrigerator = (Refrigerator)device;
                    refrigerator.StartCooling();
                    refrigerator.StopCooling();
                }
                else if (device is Oven)
                {
                    Oven oven = (Oven)device;
                    oven.StartHeating();
                    oven.StopHeating();
                }
                else if (device is RobotVacuum)
                {
                    RobotVacuum robotVacuum = (RobotVacuum)device;
                    robotVacuum.StartCleaning();
                    robotVacuum.StopCleaning();
                }
                else if (device is CoffeeMachine)
                {
                    CoffeeMachine coffeeMachine = (CoffeeMachine)device;
                    coffeeMachine.StartBrewing();
                    coffeeMachine.StopBrewing();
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
