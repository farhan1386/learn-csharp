using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._04_Loops
{
    public class DoWhileLoop
    {
        public static void Run()
        {
            // Example of do-while loop
            int k = 1;
            do
            {
                Console.WriteLine("Iteration: " + k);
                k++;
            } while (k <= 5);
        }
    }
}
