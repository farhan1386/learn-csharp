using System;

namespace Basic._02_Operators
{
    public class RelationalOperators
    {
        public static void Run()
        {
            int a = 10;
            int b = 20;

            Console.WriteLine("=== Relational Operators ===\n");

            // Less Than (<) -> Returns True if the left value is strictly smaller than the right
            // (10 < 20) => True
            Console.WriteLine($"Less Than                ({a} < {b})  : {a < b}");

            // Greater Than (>) -> Returns True if the left value is strictly larger than the right
            // (10 > 20) => False
            Console.WriteLine($"Greater Than             ({a} > {b})  : {a > b}");

            // Equal To (==) -> Returns True if BOTH values are identical
            // (10 == 20) => False
            Console.WriteLine($"Equal To                 ({a} == {b}) : {a == b}");

            // Not Equal To (!=) -> Returns True if the two values are DIFFERENT
            // (10 != 20) => True
            Console.WriteLine($"Not Equal To             ({a} != {b}) : {a != b}");

            // Less Than or Equal To (<=) -> Returns True if left is smaller OR equal to right
            // (10 <= 20) => True
            Console.WriteLine($"Less Than or Equal To    ({a} <= {b}) : {a <= b}");

            // Greater Than or Equal To (>=) -> Returns True if left is larger OR equal to right
            // (10 >= 20) => False
            Console.WriteLine($"Greater Than or Equal To ({a} >= {b}) : {a >= b}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}