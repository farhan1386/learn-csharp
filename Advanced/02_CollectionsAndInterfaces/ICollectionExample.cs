using System;
using System.Collections.Generic;

namespace Advanced._02_CollectionsAndInterfaces
{
    public class ICollectionExample
    {
        public static void Run()
        {
            ICollection<string> tags = new List<string> { "C#", "DotNet", "Backend" };

            tags.Add("LINQ");
            tags.Remove("Backend");

            Console.WriteLine($"Count: {tags.Count}");
            Console.WriteLine($"IsReadOnly: {tags.IsReadOnly}");
            Console.WriteLine($"Contains 'LINQ': {tags.Contains("LINQ")}");

            string[] snapshot = new string[tags.Count];
            tags.CopyTo(snapshot, 0);

            Console.WriteLine($"Copied Array: {string.Join(", ", snapshot)}");
        }
    }
}