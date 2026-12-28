using System;

namespace Basic._02_Operators
{
    public class NullCoalescingOperator
    {
        public static void Run()
        {
            Console.WriteLine("=== Null-Coalescing & Null-Conditional Operators ===\n");

            // 1. Null-Coalescing (??) -> Returns the fallback value ONLY if the left side is null
            // (nullableText is null) => Picks "Default Value"
            string? nullableText = null;
            string result = nullableText ?? "Default Value";
            Console.WriteLine($"Null-Coalescing (nullableText ?? ...)            : {result}");

            // 2. Null-Coalescing Assignment (??=) -> Assigns a value ONLY if the variable is currently null
            // (nullableText is null) => Sets nullableText to "Assigned Because Null"
            nullableText ??= "Assigned Because Null";
            Console.WriteLine($"Null-Coalescing Assignment (??=)                 : {nullableText}");

            // 3. Null-Conditional Member (?.) + ?? -> Safely accesses a property without crashing if null
            // (emptyName is null) => emptyName?.Length returns null => ?? falls back to 0
            string? emptyName = null;
            int length = emptyName?.Length ?? 0;
            Console.WriteLine($"Null-Conditional Member (emptyName?.Length ?? 0) : {length}");

            // 4. Null-Conditional Indexer (?[]) + ?? -> Safely reads an array item without crashing if null
            // (items is null) => items?[0] returns null => ?? falls back to "No Items Found"
            string[]? items = null;
            string firstItem = items?[0] ?? "No Items Found";
            Console.WriteLine($"Null-Conditional Indexer (items?[0] ?? ...)      : {firstItem}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}