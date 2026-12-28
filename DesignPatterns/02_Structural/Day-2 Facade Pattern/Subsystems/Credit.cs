using System;
using System.Collections.Generic;
using System.Text;
using DesignPatterns._02_Structural.Day_2_Facade_Pattern.Domain;

namespace DesignPatterns._02_Structural.Day_2_Facade_Pattern.Subsystems
{
    public class Credit
    {
        public bool HasGoodCredit(Customer c)
        {
            Console.WriteLine("Check credit for " + c.Name);
            return true;
        }
    }
}
