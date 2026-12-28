using System;
using System.Collections.Generic;
using System.Text;
using DesignPatterns._02_Structural.Day_2_Facade_Pattern.Domain;

namespace DesignPatterns._02_Structural.Day_2_Facade_Pattern.Subsystems
{
    public class Loan
    {
        public bool HasNoBadLoans(Customer c)
        {
            Console.WriteLine("Check loans for " + c.Name);
            return true;
        }
    }
}
