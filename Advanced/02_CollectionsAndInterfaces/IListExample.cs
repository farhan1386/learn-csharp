using System;
using System.Collections.Generic;

namespace Advanced._02_CollectionsAndInterfaces
{
    public class IListExample
    {
        public static void Run()
        {
            IList<string> steps = new List<string> { "Validate", "Process", "Notify" };

            steps.Insert(1, "Authorize");
            steps[2] = "ExecutePayment";

            Console.WriteLine($"Index of 'Notify': {steps.IndexOf("Notify")}");
            Console.WriteLine($"Item at index 1: {steps[1]}");

            steps.RemoveAt(0);

            Console.WriteLine("\nUpdated Pipeline Steps:");
            for (int i = 0; i < steps.Count; i++)
            {
                Console.WriteLine($" [{i}] {steps[i]}");
            }
        }
    }
}