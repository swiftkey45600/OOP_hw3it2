using System;
using System.Collections.Generic;

namespace SmartHomeSystem
{
    public class EventLogger
    {
        private readonly List<string> log = new List<string>();

        public void Log(string message)
        {
            // Implement adding a message to the log with a timestamp.
            log.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
        }

        public void ShowLog()
        {
            // Implement displaying the log entries in the console.
            if (log.Count == 0)
            {
                Console.WriteLine("The log is empty.");
                return;
            }
            else
            {
                Console.WriteLine("LOG:");
            }
            foreach (var logString in log)
            {
                Console.WriteLine(logString);
            }
        }
    }
}
