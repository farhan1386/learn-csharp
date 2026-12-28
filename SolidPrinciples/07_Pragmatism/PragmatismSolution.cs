using System;

namespace SolidPrinciples._07_Pragmatism
{
    public class PragmatismSolution
    {
        public static void Run()
        {
            var logger = new SystemMetadataLogger();
            logger.DisplaySystemMetadata();
        }
    }

    public static class ApplicationSettings
    {
        public const string Version = "v1.0.0-Stable";
    }

    public class SystemMetadataLogger
    {
        public void DisplaySystemMetadata()
        {
            Console.WriteLine($"System Metadata Engine: {ApplicationSettings.Version}");
        }
    }
}