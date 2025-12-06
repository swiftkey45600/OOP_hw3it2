using System;
using System.Collections.Generic;

namespace MySmartHome.Devices
{
    public class AirConditioner : ISmartDevice
    {
        public string name { get; }
        private int minTemperature = 18;
        private int maxTemperature = 25;
        private bool isOn;
        public AirConditioner(string name)
        {
            this.name = name ?? throw new ArgumentNullException(nameof(name));
        }

        public void HandleDayTimeChanged(object sender, DayTimeChangedEventArgs e)
        {
            return;
        }

        public void HandleTemperatureChanged(object sender, TemperatureChangedEventArgs e)
        {
            if (e.temperature > maxTemperature && !isOn)
            {
                isOn = true;
                Console.WriteLine($"{name} turned ON (high temperature)");
            }
            else if (e.temperature < minTemperature && isOn)
            {
                isOn = false;
                Console.WriteLine($"{name} turned OFF (low temperature)");
            }
        }
        public void HandleMotionDetected(object sender, EventArgs e)
        {
            return;
        }

        public void Configure(Dictionary<string, object> settings)
        {
            if (settings.ContainsKey("MinTemperature"))
                minTemperature = (int)settings["MinTemperature"];
            if (settings.ContainsKey("MaxTemperature"))
                maxTemperature = (int)settings["MaxTemperature"];

            Console.WriteLine($"Air Conditioner configured: Min={minTemperature}°C, Max={maxTemperature}°C.");
        }

        public void ExecuteCommand(string command)
        {
            command = command.ToLower();
            if (command == "on")
            {
                isOn = true;
                Console.WriteLine("Air Conditioner manually turned ON.");
            }
            else if (command == "off")
            {
                isOn = false;
                Console.WriteLine("Air Conditioner manually turned OFF.");
            }
            else
            {
                throw new ArgumentException("Invalid command for Air Conditioner.");
            }
        }
    }
}
