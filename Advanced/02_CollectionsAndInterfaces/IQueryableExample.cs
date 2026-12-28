using System;
using System.Collections.Generic;
using System.Linq;

namespace Advanced._02_CollectionsAndInterfaces
{
    public class IQueryableExample
    {
        public static void Run()
        {
            var data = new List<ProductItem>
            {
                new("Laptop", 85000m, true),
                new("Mouse", 1200m, true),
                new("Monitor", 22000m, false),
                new("Keyboard", 3500m, true)
            };

            IQueryable<ProductItem> queryable = data.AsQueryable();

            IQueryable<string> expressionQuery = queryable
                .Where(p => p.InStock && p.Price >= 3000m)
                .OrderByDescending(p => p.Price)
                .Select(p => $"{p.Name} ({p.Price:N0})");

            Console.WriteLine($"Provider: {expressionQuery.Provider.GetType().Name}");
            Console.WriteLine($"Expression Tree: {expressionQuery.Expression}\n");

            Console.WriteLine("Materialized Results:");
            foreach (string item in expressionQuery)
            {
                Console.WriteLine($" - {item}");
            }
        }

        private record ProductItem(string Name, decimal Price, bool InStock);
    }
}
