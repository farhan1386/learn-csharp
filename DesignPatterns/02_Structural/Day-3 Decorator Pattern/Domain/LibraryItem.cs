using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns._02_Structural.Day_3_Decorator_Pattern.Domain
{
    public abstract class LibraryItem
    {
        private int numCopies;

        public int NumCopies
        {
            get { return numCopies; }
            set { numCopies = value; }
        }

        public abstract void Display();
    }
}