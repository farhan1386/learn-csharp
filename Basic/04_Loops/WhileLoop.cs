using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._04_Loops
{
    public class WhileLoop
    {
        public static void Run()
        {
            // Example of while loop
            int j = 1;
            while (j <= 5)
            {
                Console.WriteLine("Iteration: " + j);
                j++;
            }
        }
    }
}
