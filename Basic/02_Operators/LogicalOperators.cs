using System;

namespace Basic._02_Operators
{
    public class LogicalOperators
    {
        public static void Run()
        {
            int a = 10;
            int b = 20;

            Console.WriteLine("=== Logical Operators ===\n");

            // 1. Conditional (Short-Circuiting) Logical Operators
            Console.WriteLine("1. Conditional Logical Operators:");

            // Logical AND (&&) -> Returns True ONLY if BOTH conditions are True (stops early if first is False)
            // (10 < 15 is True) AND (20 > 15 is True) => True
            Console.WriteLine($"Logical AND ({a} < 15 && {b} > 15) : {a < 15 && b > 15}");

            // Logical OR (||) -> Returns True if AT LEAST ONE condition is True (stops early if first is True)
            // (10 < 15 is True) OR (20 < 15 is False) => True (one True is enough!)
            Console.WriteLine($"Logical OR  ({a} < 15 || {b} < 15) : {a < 15 || b < 15}");

            // Logical NOT (!) -> Reverses the result (True becomes False, False becomes True)
            // (10 < 15 is True) => ! flips it to False
            Console.WriteLine($"Logical NOT !({a} < 15)            : {!(a < 15)}");

            // 2. Boolean Logical Operators (Always evaluate BOTH sides)
            bool isTrue = true;
            bool isFalse = false;

            Console.WriteLine("\n2. Boolean Logical Operators:");

            // Boolean AND (&) -> Checks BOTH sides; returns True ONLY if BOTH are True
            // (True & False) => False
            Console.WriteLine($"Boolean AND ({isTrue} & {isFalse}) : {isTrue & isFalse}");

            // Boolean OR (|) -> Checks BOTH sides; returns True if AT LEAST ONE is True
            // (True | False) => True
            Console.WriteLine($"Boolean OR  ({isTrue} | {isFalse}) : {isTrue | isFalse}");

            // Boolean XOR (^) -> Returns True ONLY if the two sides are DIFFERENT
            // (True ^ False) => True (both are different!)
            Console.WriteLine($"Boolean XOR ({isTrue} ^ {isFalse}) : {isTrue ^ isFalse}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}