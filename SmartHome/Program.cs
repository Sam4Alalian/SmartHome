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
        }
    }
}
