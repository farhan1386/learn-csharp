using System;
using System.Collections.Generic;

namespace Advanced._05_DelegatesAndLambdas
{
    public class BuiltInDelegatesAndEvents
    {
        public static void Run()
        {
            Console.WriteLine("--- Built-In Delegates & Events Demo ---\n");

            var scores = new List<int> { 42, 88, 95, 61, 77 };

            Predicate<int> isDistinction = score => score >= 85;
            List<int> distinctions = scores.FindAll(isDistinction);
            Console.WriteLine($"Predicate (>= 85): {string.Join(", ", distinctions)}");

            Comparison<int> descending = (a, b) => b.CompareTo(a);
            scores.Sort(descending);
            Console.WriteLine($"Comparison (Descending): {string.Join(", ", scores)}");

            var monitor = new TemperatureMonitor(threshold: 75.0);

            void OnOverheat(object? sender, TemperatureAlertEventArgs e)
                => Console.WriteLine($"[ALERT] Sensor '{e.SensorId}' hit {e.Temperature}°C (Limit: {e.Threshold}°C)");

            monitor.Overheated += OnOverheat;

            monitor.RecordReading("Server-Rack-A", 68.5);
            monitor.RecordReading("Server-Rack-A", 81.2);

            monitor.Overheated -= OnOverheat;
            monitor.RecordReading("Server-Rack-A", 84.0);
        }

        private sealed class TemperatureMonitor
        {
            private readonly double _threshold;

            public event EventHandler<TemperatureAlertEventArgs>? Overheated;

            public TemperatureMonitor(double threshold) => _threshold = threshold;

            public void RecordReading(string sensorId, double currentTemp)
            {
                Console.WriteLine($"Reading [{sensorId}]: {currentTemp}°C");

                if (currentTemp > _threshold)
                {
                    Overheated?.Invoke(this, new TemperatureAlertEventArgs(sensorId, currentTemp, _threshold));
                }
            }
        }

        private sealed class TemperatureAlertEventArgs : EventArgs
        {
            public string SensorId { get; }
            public double Temperature { get; }
            public double Threshold { get; }

            public TemperatureAlertEventArgs(string sensorId, double temperature, double threshold)
            {
                SensorId = sensorId;
                Temperature = temperature;
                Threshold = threshold;
            }
        }
    }
}
