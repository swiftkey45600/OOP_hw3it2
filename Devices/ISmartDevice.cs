using System;
using System.Collections.Generic;
public class DayTimeChangedEventArgs : EventArgs
{
    public string timeOfDay { get; }

    public DayTimeChangedEventArgs(string timeOfDay)
    {
        this.timeOfDay = timeOfDay?.ToLower() ?? throw new ArgumentNullException(nameof(timeOfDay));
    }
}

public class TemperatureChangedEventArgs : EventArgs
{
    public int temperature { get; }

    public TemperatureChangedEventArgs(int temperature)
    {
        this.temperature = temperature;
    }
}
namespace MySmartHome.Devices
{
    public interface ISmartDevice
    {
        string name { get; }
        void HandleDayTimeChanged(object sender, DayTimeChangedEventArgs e);
        void HandleTemperatureChanged(object sender, TemperatureChangedEventArgs e);
        void HandleMotionDetected(object sender, EventArgs e);
        void Configure(Dictionary<string, object> settings);
        void ExecuteCommand(string command);
    }
}
