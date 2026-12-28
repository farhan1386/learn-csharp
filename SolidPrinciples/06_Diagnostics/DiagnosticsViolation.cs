using System;

namespace SolidPrinciples._06_Diagnostics
{ 
    public class DiagnosticsViolation
    {
        public static void Run()
        {
            var processor = new DiagnosticsViolation();
            processor.ProcessUserAction("Admin");
            processor.ProcessUserAction("Guest");
        }
        public void ProcessUserAction(string userRole)
        {
            // ? Code Smell: Type-checking switch blocks. 
            // Indicates Open-Closed Principle violation.
            switch (userRole)
            {
                case "Admin":
                    Console.WriteLine("Accessing database configurations...");
                    break;
                case "Guest":
                    // ? Code Smell: Throwing NotImplementedException inside shared processing routines.
                    // Indicates Liskov Substitution Principle violation.
                    throw new NotImplementedException("Guests cannot modify database states.");
            }
        }
    }
}