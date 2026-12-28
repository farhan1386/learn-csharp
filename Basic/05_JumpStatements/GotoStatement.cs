using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._05_JumpStatements
{
    public class GotoStatement
    {
        public static void Run()
        {
            int number = 10;
            if (number > 0)
            {
                goto PositiveNumber; 
            }
            else
            {
                goto NonPositiveNumber; 
            }

        PositiveNumber:
            Console.WriteLine("The number is positive.");
            return;
        NonPositiveNumber:
            Console.WriteLine("The number is zero or negative.");
        }
    }
}