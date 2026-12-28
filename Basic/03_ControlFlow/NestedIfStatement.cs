using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._03_ControlFlow
{
    public class NestedIfStatement
    {
        public static void Run()
        {
            int number = 10;
            if (number > 0)
            {
                Console.WriteLine("The number is positive.");
                if (number % 2 == 0)
                {
                    Console.WriteLine("The number is even.");
                }
                else
                {
                    Console.WriteLine("The number is odd.");
                }
            }
            else if (number < 0)
            {
                Console.WriteLine("The number is negative.");
            }
            else
            {
                Console.WriteLine("The number is zero.");
            }
        }
    }
}
