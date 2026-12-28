using System;
using System.Collections.Generic;
using System.Text;
using DesignPatterns._02_Structural.Day_2_Facade_Pattern.Domain;

namespace DesignPatterns._02_Structural.Day_2_Facade_Pattern.Subsystems
{
    public class Bank
    {
        public bool HasSufficientSavings(Customer c, int amount)
        {
            Console.WriteLine("Check bank for " + c.Name);
            return true;
        }
    }
}
