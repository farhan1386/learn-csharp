using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._06_Keywords
{
    public class InterfaceKeyword
    {
        public static void Run()
        {
            List<ILogger> loggers = new List<ILogger>
            {
                new ConsoleLogger(),
                new FileLogger()
            };

            foreach (var logger in loggers)
            {
                logger.Log("Application started successfully.");
            }

            Console.ReadLine();
        }
    }

    public interface ILogger
    {
        void Log(string message);
    }

    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[Console Log]: {message}");
        }
    }

    public class FileLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[File Log]: Writing '{message}' to text file.");
        }
    }
}