using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._04_Loops
{
    public class ForEachLoop
    {
        public static void Run()
        {
            // Example of foreach loop
            string[] dishes = { "Salad", "Chicken", "Burger" };
            foreach (string dish in dishes)
            {
                Console.WriteLine("Dish: " + dish);
            }
        }
    }
}
