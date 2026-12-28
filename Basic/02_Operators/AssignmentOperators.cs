using System;

namespace Basic._02_Operators
{
    public class AssignmentOperators
    {
        public static void Run()
        {
            Console.WriteLine("=== Assignment Operators in C# ===\n");

            // 1. Simple & Arithmetic Compound Assignments
            Console.WriteLine("1. Simple & Arithmetic Compound Assignments:");

            // Simple Assignment (=) -> Stores the right-hand value into the variable
            // x becomes 10
            int x = 10;
            Console.WriteLine($"Simple Assignment (x = 10)          : {x}");

            // Addition Assignment (+=) -> Adds right value to x and saves the result (x = x + 5)
            // (10 + 5) => 15
            x += 5;
            Console.WriteLine($"Addition Assignment (x += 5)        : {x}");

            // Subtraction Assignment (-=) -> Subtracts right value from x and saves it (x = x - 3)
            // (15 - 3) => 12
            x -= 3;
            Console.WriteLine($"Subtraction Assignment (x -= 3)     : {x}");

            // Multiplication Assignment (*=) -> Multiplies x by right value and saves it (x = x * 2)
            // (12 * 2) => 24
            x *= 2;
            Console.WriteLine($"Multiplication Assignment (x *= 2)  : {x}");

            // Division Assignment (/=) -> Divides x by right value and saves it (x = x / 4)
            // (24 / 4) => 6
            x /= 4;
            Console.WriteLine($"Division Assignment (x /= 4)        : {x}");

            // Remainder Assignment (%=) -> Saves the remainder after dividing x by 4 (x = x % 4)
            // (6 % 4) => 2
            x %= 4;
            Console.WriteLine($"Remainder Assignment (x %= 4)       : {x}");

            // 2. Bitwise & Shift Compound Assignments
            Console.WriteLine("\n2. Bitwise & Shift Compound Assignments:");

            // Bitwise AND Assignment (&=) -> Keeps 1-bits present in BOTH numbers (bits = bits & 3)
            // (0101 & 0011) => 0001 (1)
            int bits = 5;
            bits &= 3;
            Console.WriteLine($"Bitwise AND Assignment (bits &= 3)  : {bits}");

            // Bitwise OR Assignment (|=) -> Sets a bit to 1 if EITHER number has a 1 (bits = bits | 2)
            // (0001 | 0010) => 0011 (3)
            bits |= 2;
            Console.WriteLine($"Bitwise OR Assignment (bits |= 2)   : {bits}");

            // Bitwise XOR Assignment (^=) -> Sets a bit to 1 ONLY if bits are DIFFERENT (bits = bits ^ 6)
            // (0011 ^ 0110) => 0101 (5)
            bits ^= 6;
            Console.WriteLine($"Bitwise XOR Assignment (bits ^= 6)  : {bits}");

            // Left Shift Assignment (<<=) -> Shifts bits left by 2 places (same as multiplying by 4)
            // (0101 << 2) => 0001 0100 (20)
            bits <<= 2;
            Console.WriteLine($"Left Shift Assignment (bits <<= 2)  : {bits}");

            // Right Shift Assignment (>>=) -> Shifts bits right by 1 place (same as dividing by 2)
            // (20 >> 1) => 10
            bits >>= 1;
            Console.WriteLine($"Right Shift Assignment (bits >>= 1) : {bits}");

            // Unsigned Right Shift (>>>=) -> Shifts bits right and fills empty left bits with 0
            // (-16 >>> 2) => 1073741820
            int neg = -16;
            neg >>>= 2;
            Console.WriteLine($"Unsigned Right Shift (neg >>>= 2)   : {neg}");

            // 3. Null-Coalescing Assignment (C# 8.0+)
            Console.WriteLine("\n3. Null-Coalescing Assignment (C# 8.0+):");

            // Null-Coalescing Assignment (??=) -> Assigns a value ONLY if the variable is currently null
            // (text is null) => Assigns "Default Value"
            string? text = null;
            text ??= "Default Value";
            Console.WriteLine($"Null-Coalescing (text ??= ...)      : {text}");

            // (text is NOT null) => Skips assignment and keeps "Default Value"
            text ??= "Ignored Value";
            Console.WriteLine($"Null-Coalescing (non-null skipped)  : {text}");

            // 4. Ref Assignment (C# 7.3+)
            Console.WriteLine("\n4. Ref Assignment (C# 7.3+):");

            // Ref Assignment (= ref) -> Points a ref variable to another variable's memory location
            // refVar starts pointing to 'first' (100)
            int first = 100;
            int second = 200;
            ref int refVar = ref first;
            Console.WriteLine($"Ref initial target (refVar)         : {refVar}");

            // Rebinds refVar so it now points to 'second' (200) instead of 'first'
            refVar = ref second;
            Console.WriteLine($"Ref reassigned (refVar = ref second): {refVar}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}