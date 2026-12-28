using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._01_DataTypes
{
    public class TypeCastingAndParsing
    {
        public static void Run()
        {
            int intValue = 42;
            double doubleValue = intValue; 
            Console.WriteLine($"Implicit Casting: int {intValue} to double {doubleValue}");
         
            double anotherDouble = 9.78;
            int anotherInt = (int)anotherDouble; 
            Console.WriteLine($"Explicit Casting: double {anotherDouble} to int {anotherInt}");
          
            string numberString = "123";
            if (int.TryParse(numberString, out int parsedInt))
            {
                Console.WriteLine($"Parsed '{numberString}' to int: {parsedInt}");
            }
            else
            {
                Console.WriteLine($"Failed to parse '{numberString}' to int.");
            }
            string invalidNumberString = "abc";
            if (int.TryParse(invalidNumberString, out _))
            {
                Console.WriteLine($"Parsed '{invalidNumberString}' successfully.");
            }
            else
            {
                Console.WriteLine($"Failed to parse '{invalidNumberString}' to int.");
            }
        }
    }
}
