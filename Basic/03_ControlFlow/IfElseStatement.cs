using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._03_ControlFlow
{
    public class IfElseStatement
    {
        public static void Run()
        {
            // Example of if-else statement
            bool isVegetarian = true;
            if (isVegetarian)
            {
                Console.WriteLine("Order Salad");
            }
            else if (!isVegetarian)
            {
                Console.WriteLine("Order Chicken");
            }
            else
            {
                Console.WriteLine("Order Burger");
            }
        }
    }
}
