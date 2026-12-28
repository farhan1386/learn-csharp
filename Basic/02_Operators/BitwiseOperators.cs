using System;

namespace Basic._02_Operators
{
    public class BitwiseOperators
    {
        public static void Run()
        {
            int valueOne = 5; // Binary: 0101
            int valueTwo = 3; // Binary: 0011

            Console.WriteLine("=== Bitwise Operators ===\n");

            // Bitwise AND (&) -> Compares each bit; returns 1 ONLY if BOTH bits are 1
            // (0101 & 0011) => 0001 (1)
            int andResult = valueOne & valueTwo;
            Console.WriteLine($"Bitwise AND ({valueOne} & {valueTwo}) : {andResult}");

            // Bitwise OR (|) -> Compares each bit; returns 1 if AT LEAST ONE bit is 1
            // (0101 | 0011) => 0111 (7)
            int orResult = valueOne | valueTwo;
            Console.WriteLine($"Bitwise OR  ({valueOne} | {valueTwo}) : {orResult}");

            // Bitwise XOR (^) -> Compares each bit; returns 1 ONLY if the bits are DIFFERENT
            // (0101 ^ 0011) => 0110 (6)
            int xorResult = valueOne ^ valueTwo;
            Console.WriteLine($"Bitwise XOR ({valueOne} ^ {valueTwo}) : {xorResult}");

            // Bitwise NOT (~) -> Flips every 0 bit to 1 and every 1 bit to 0
            // (~5) => -6 (in two's complement binary)
            int notResult = ~valueOne;
            Console.WriteLine($"Bitwise NOT (~{valueOne})    : {notResult}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}