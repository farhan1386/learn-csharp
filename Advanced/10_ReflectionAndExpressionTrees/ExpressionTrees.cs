using System.Reflection;

namespace Advanced._10_ReflectionAndExpressionTrees
{
    public class ReflectionBasics
    {
        public static void Run()
        {
            Type serviceType = typeof(AuditLogger);
            Console.WriteLine($"Inspecting Type: {serviceType.FullName}");

            Console.WriteLine("\nProperties:");
            foreach (PropertyInfo prop in serviceType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                Console.WriteLine($" - {prop.Name} ({prop.PropertyType.Name})");
            }

            Console.WriteLine("\nMethods:");
            foreach (MethodInfo method in serviceType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                Console.WriteLine($" - {method.Name}() -> {method.ReturnType.Name}");
            }

            object instance = Activator.CreateInstance(serviceType)!;
            serviceType.GetProperty(nameof(AuditLogger.Environment))!.SetValue(instance, "Production");

            MethodInfo logMethod = serviceType.GetMethod(nameof(AuditLogger.FormatEntry))!;
            object? output = logMethod.Invoke(instance, new object[] { "UserLoggedIn" });

            Console.WriteLine($"\nDynamic Invocation Output: {output}");
        }

        private class AuditLogger
        {
            public string Environment { get; set; } = "Development";

            public string FormatEntry(string eventName)
                => $"[{Environment}] Event recorded: {eventName}";
        }
    }
}