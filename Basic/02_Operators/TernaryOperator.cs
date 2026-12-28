using System;

namespace Basic._02_Operators
{
    public class TernaryOperator
    {
        public static void Run()
        {
            int a = 10;
            int b = 20;

            Console.WriteLine("=== Ternary Conditional Operator (?:) ===\n");

            // 1. Basic Ternary Operator (condition ? trueValue : falseValue) -> Short form of an if-else statement
            // (10 > 20 is False) => Picks the second value ("10 is not greater than 20")
            string comparison = (a > b) ? $"{a} is greater than {b}" : $"{a} is not greater than {b}";
            Console.WriteLine($"Basic Ternary  : {comparison}");

            // 2. Nested Ternary Operator -> Checks multiple conditions in one line (like if / else if / else)
            // Step 1: (10 > 20 is False) => Moves to the second check (10 < 20)
            // Step 2: (10 < 20 is True)  => Picks "Smaller"
            string relationship = (a > b) ? "Greater" : (a < b) ? "Smaller" : "Equal";
            Console.WriteLine($"Nested Ternary : {a} is {relationship} compared to {b}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}