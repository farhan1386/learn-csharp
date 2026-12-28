using System;

namespace Basic._02_Operators
{
    public class IncrementDecrementOperators
    {
        public static void Run()
        {
            int valueOne = 10;
            int valueTwo = 20;

            Console.WriteLine("=== Increment and Decrement Operators ===\n");

            Console.WriteLine($"Initial value of valueOne : {valueOne}");
            Console.WriteLine($"Initial value of valueTwo : {valueTwo}\n");

            // Increment (++) -> Increases the variable's value by 1
            // (10 + 1) => 11
            valueOne++;
            Console.WriteLine($"After incrementing (valueOne++) : {valueOne}");

            // Decrement (--) -> Decreases the variable's value by 1
            // (20 - 1) => 19
            valueTwo--;
            Console.WriteLine($"After decrementing (valueTwo--) : {valueTwo}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}