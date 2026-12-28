using System;

namespace Basic._06_Keywords
{
    public class ConstModifierKeyword
    {
        public const double Pi = 3.14159;
        public const string AppVersion = "1.0.0";

        public static void Run()
        {
            double radius = 5.0;
            double area = Pi * radius * radius;

            Console.WriteLine("=== CONST COMPILE-TIME CONSTANT ===");
            Console.WriteLine($"App Version : {AppVersion}");
            Console.WriteLine($"Circle Area : {area:F2}");
        }
    }
}