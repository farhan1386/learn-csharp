using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._05_JumpStatements
{
    public class ReturnStatement
    {
        public static void Run()
        {
            int result = AddNumbers(5, 10);
            Console.WriteLine($"The sum is: {result}");
        }

        static int AddNumbers(int a, int b)
        {
            return a + b; 
        }
    }
}