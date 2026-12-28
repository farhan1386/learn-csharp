using System;

namespace Basic._06_Keywords
{
    public class ReadonlyModifierKeyword
    {
        public readonly DateTime CreatedAt;
        public readonly string EnvironmentName = "Production";

        public ReadonlyModifierKeyword()
        {
            CreatedAt = DateTime.Now;
        }

        public static void Run()
        {
            var config = new ReadonlyModifierKeyword();

            Console.WriteLine("=== READONLY RUNTIME CONSTANT ===");
            Console.WriteLine($"Environment : {config.EnvironmentName}");
            Console.WriteLine($"Created At  : {config.CreatedAt:HH:mm:ss}");
        }
    }
}