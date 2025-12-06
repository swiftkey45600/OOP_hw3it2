using System;
using System.Collections.Generic;

namespace MySmartHome.Devices
{
    public class Heater : ISmartDevice
    {
        public string name { get; }
        private int minTemperature = 10;
        private bool isOn;

        public Heater(string name)
        {
            this.name = name ?? throw new ArgumentNullException(nameof(name));
        }
        public void HandleDayTimeChanged(object sender, DayTimeChangedEventArgs e)
        {
            return;
        }
        public void HandleTemperatureChanged(object sender, TemperatureChangedEventArgs e)
        {
            if (e.temperature < minTemperature && !isOn)
            {
                isOn = true;
                Console.WriteLine("Heater turned ON (Low Temperature).");
            }
            else if (e.temperature >= minTemperature && isOn)
            {
                isOn = false;
                Console.WriteLine("Heater turned OFF (High Temperature).");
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

            Console.WriteLine($"Heater configured: Min={minTemperature}°C");
        }

        public void ExecuteCommand(string command)
        {
            
            command = command.ToLower();
            if (command == "on")
            {
                isOn = true;
                Console.WriteLine("Heater manually turned ON.");
            }
            else if (command == "off")
            {
                isOn = false;
                Console.WriteLine("Heater manually turned OFF.");
            }
            else
            {
                throw new ArgumentException("Invalid command for Heater.");
            }
        }
    }
}
