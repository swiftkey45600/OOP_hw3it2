using System;
using System.Collections.Generic;

namespace MySmartHome.Devices
{
    public class Light : ISmartDevice
    {
        public string name { get; }
        private bool isOn;
        private int brightness = 400;
        private int lightTemperature = 4000;
        public Light(string name)
        {
            this.name = name ?? throw new ArgumentNullException(nameof(name));
        }
        public void HandleDayTimeChanged(object sender, DayTimeChangedEventArgs e)
        {
            if (e.timeOfDay == "morning" && !isOn)
            {
                isOn = true;
                Console.WriteLine("Light turned ON (Morning).");
            }
            else if (e.timeOfDay == "night" && isOn)
            {
                isOn = false;
                Console.WriteLine("Light turned OFF (Night).");
            }
        }

        public void HandleTemperatureChanged(object sender, TemperatureChangedEventArgs e)
        {
            return;
        }

        public void HandleMotionDetected(object sender, EventArgs e)
        {
            return;
        }
        public void Configure(Dictionary<string, object> settings)
        {
            if (settings.ContainsKey("brightness"))
            {
                brightness = (int)settings["brightness"];
            }
            if (settings.ContainsKey("lightTemperature"))
            {
                lightTemperature = (int)settings["lightTemperature"];
            }
            Console.WriteLine($"Light configured: Brightness={brightness}°C, Light Temperature={lightTemperature}°lm.");
        }

        public void ExecuteCommand(string command)
        {
            
            command = command.ToLower();
            if (command == "on")
            {
                isOn = true;
                Console.WriteLine("Light manually turned ON.");
            }
            else if (command == "off")
            {
                isOn = false;
                Console.WriteLine("Light manually turned OFF.");
            }
            else
            {
                throw new ArgumentException("Invalid command for Light.");
            }
        }
    }
}
