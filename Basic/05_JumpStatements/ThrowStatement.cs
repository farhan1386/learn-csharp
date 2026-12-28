using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._05_JumpStatements
{
    public class ThrowStatement
    {
        public static void Run()
        {
            try
            {
                int number = -5;
                if (number < 0)
                {
                    throw new ArgumentException("Number cannot be negative.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.ReadLine();
        }
    }
}