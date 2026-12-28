using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced._02_CollectionsAndInterfaces
{
    public class IEnumerableExample
    {
        // Property holding the sequence of days
        public IEnumerable<DayOfWeek> DayOfWeeks { get; set; }

        // Constructor to initialize the property
        public IEnumerableExample()
        {
            // An Array implements IEnumerable, making it a perfect fit
            DayOfWeeks = new DayOfWeek[]
            {
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday,
                DayOfWeek.Saturday,
                DayOfWeek.Sunday
            };
        }

        public static void Run()
        {
            IEnumerableExample example = new IEnumerableExample();

            Console.WriteLine("Days of the week:");
            // You can loop through the IEnumerable using foreach
            foreach (var day in example.DayOfWeeks)
            {
                Console.WriteLine($"- {day}");
            }
        }
    }
}
