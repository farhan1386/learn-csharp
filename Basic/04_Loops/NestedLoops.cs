using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._04_Loops
{
    public class NestedLoops
    {
        public static void Run()
        {
            // Example of nested loops
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("Outer loop iteration: " + i);
                for (int j = 1; j <= 2; j++)
                {
                    Console.WriteLine("  Inner loop iteration: " + j);
                }
            }
        }
    }
}
