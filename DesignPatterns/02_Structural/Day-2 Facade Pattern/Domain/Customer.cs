using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns._02_Structural.Day_2_Facade_Pattern.Domain
{
    public class Customer
    {
        private string name;

        public Customer(string name)
        {
            this.name = name;
        }

        public string Name
        {
            get { return name; }
        }
    }
}