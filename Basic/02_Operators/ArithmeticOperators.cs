using System;

namespace Basic._02_Operators
{
    public class ArithmeticOperators
    {
        public static void Run()
        {
            int a = 15;
            int b = 5;

            Console.WriteLine("=== Arithmetic Operators in C# ===\n");

            // Addition (+) -> Adds two numbers together
            // (15 + 5) => 20
            Console.WriteLine($"Addition       : {a} + {b} = {a + b}");

            // Subtraction (-) -> Subtracts the right number from the left number
            // (15 - 5) => 10
            Console.WriteLine($"Subtraction    : {a} - {b} = {a - b}");

            // Multiplication (*) -> Multiplies two numbers
            // (15 * 5) => 75
            Console.WriteLine($"Multiplication : {a} * {b} = {a * b}");

            // Division (/) -> Divides left by right (drops decimals when both are int)
            // (15 / 5) => 3
            Console.WriteLine($"Division       : {a} / {b} = {a / b}");

            // Modulus (%) -> Returns the remainder left over after division
            // (15 % 5) => 0 (15 divides evenly by 5)
            Console.WriteLine($"Modulus        : {a} % {b} = {a % b}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}