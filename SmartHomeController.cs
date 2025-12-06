using System;
using System.Collections.Generic;
using MySmartHome.Devices;

namespace SmartHomeSystem
{
    public class SmartHomeController
    {
        public event EventHandler<DayTimeChangedEventArgs> OnDayTimeChanged;
        public event EventHandler<TemperatureChangedEventArgs> OnTemperatureChanged;
        public event EventHandler OnMotionDetected;

        private readonly Dictionary<string, ISmartDevice> devices = new Dictionary<string, ISmartDevice>();
        private readonly EventLogger logger = new EventLogger();

        public void RegisterDevice(ISmartDevice device)
        {
            if (device == null) throw new ArgumentNullException(nameof(device));
            if (devices.ContainsKey(device.name))
            {
                logger.Log($"ERROR: Device with name '{device.name}' is already registered");
                return;
            }
            if (device.name == null)
            {
                logger.Log("ERROR: Device name cannot be null");
                return;
            }
            devices[device.name] = device;
            logger.Log($"{device.name} was successfully registered");
            OnDayTimeChanged += device.HandleDayTimeChanged;
            OnTemperatureChanged += device.HandleTemperatureChanged;
            OnMotionDetected += device.HandleMotionDetected;
        }

        public void ChangeDayTime(string timeOfDay)
        {
            if (timeOfDay == null)
            {
                logger.Log("ERROR: timeOfDay cannot be null");
                return; 
            }
            timeOfDay = timeOfDay.ToLower();
            logger.Log($"Daytime changed to {timeOfDay}.");
            OnDayTimeChanged?.Invoke(this, new DayTimeChangedEventArgs(timeOfDay));
        }

        public void ChangeTemperature(int temperature)
        {
            logger.Log($"Temperature changed to {temperature}.");
            OnTemperatureChanged?.Invoke(this, new TemperatureChangedEventArgs(temperature));
        }

        public void DetectMotion()
        {
            logger.Log("Motion was detected");
            OnMotionDetected?.Invoke(this, EventArgs.Empty);

        }

        public void TriggerDevice(string deviceName, string command)
        {
            var device = devices.FirstOrDefault(kvp => kvp.Key.Equals(deviceName, StringComparison.OrdinalIgnoreCase)).Value;
            if (device == null)
            {
                logger.Log($"ERROR: The device with name '{deviceName}' was not found");
                return;
            }
            try
            {
                logger.Log($"Manual control: {deviceName} -> {command}");
                device.ExecuteCommand(command);
            }
            catch (Exception ex)
            {
                logger.Log($"ERROR for '{command}': {ex.Message}");
            }
        }

        public void ShowLog()
        {
            logger.ShowLog();
        }
    }
}
