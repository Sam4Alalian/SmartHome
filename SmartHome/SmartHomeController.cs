using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class SmartHomeController
    {
        private readonly List<Appliance> _devices = new();

        public void AddDevice(Appliance device)
        {
            _devices.Add(device);
        }

        public void TurnOnAll()
        {
            foreach (Appliance device in _devices)
            {
                device.TurnOn();
            }
        }

        public void TurnOffAll()
        {
            foreach (Appliance device in _devices)
            {
                device.TurnOff();
            }
        }

        public void PrintStatusReport()
        {
            foreach (Appliance device in _devices)
            {
                Console.WriteLine($"{device.GetInfo()}, IsOn: {device.IsOn}");
            }
        }

        public double GetTotalDailyEnergyUsage()
        {
            double total = 0;

            foreach (Appliance device in _devices)
            {
                total += device.GetDailyEnergyUsage();
            }

            return total;
        }

        public void ScheduleAllSchedulableDevices(DateTime time)
        {
            foreach (Appliance device in _devices)
            {
                if (device is ISchedulable schedulableDevice)
                {
                    schedulableDevice.Schedule(time);
                }
            }
        }
    }
}
