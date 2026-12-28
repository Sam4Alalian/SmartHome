namespace SmartHome
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Washer washer = new Washer("LG", 8);

            washer.StartWash();
            washer.StopWash();
            washer.PrintWashEnergy();

            Refrigerator refrigerator = new Refrigerator("Samsung", 4);

            refrigerator.StartCooling();
            refrigerator.StopCooling();
            refrigerator.PrintCoolingEnergy();

            Oven oven = new Oven("Electrolux", 250);

            oven.StartHeating();
            oven.StopHeating();
            oven.PrintHeatingEnergy();

            RobotVacuum robotVacuum = new RobotVacuum("Xiaomi", 80);

            robotVacuum.StartCleaning();
            robotVacuum.StopCleaning();
            robotVacuum.PrintCleaningEnergy();
        }
    }
}
