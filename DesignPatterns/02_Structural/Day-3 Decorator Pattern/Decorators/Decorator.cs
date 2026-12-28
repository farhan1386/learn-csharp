using DesignPatterns._02_Structural.Day_3_Decorator_Pattern.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns._02_Structural.Day_3_Decorator_Pattern.Decorators
{
    public abstract class Decorator : LibraryItem
    {
        protected LibraryItem libraryItem;
        // Constructor
        public Decorator(LibraryItem libraryItem)
        {
            this.libraryItem = libraryItem;
        }
        public override void Display()
        {
            libraryItem.Display();
        }
    }
}
