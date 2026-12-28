using System;
using System.Collections.Generic;
using System.Numerics;

namespace Advanced._03_GenericsAndLinearStructures
{
    public class GenericConstraints
    {
        public static void Run()
        {
            Console.WriteLine("--- Generic Constraints Demo ---\n");

            var repo = new EntityRepository<Customer>();
            Customer created = repo.CreateNew();
            created.Name = "Ananya";
            repo.Add(created);
            repo.Add(new Customer { Id = 2, Name = "Vikram" });

            Console.WriteLine($"Repository Count: {repo.Count}");

            int maxScore = Max(84, 97);
            string maxName = Max("Aarav", "Zoya");
            Console.WriteLine($"Max Int: {maxScore} | Max String: {maxName}");

            decimal total = SumValues(new[] { 120.50m, 299.50m, 80.00m });
            Console.WriteLine($"Generic Math Total: {total:N2}");
        }

        private static T Max<T>(T first, T second) where T : IComparable<T>
            => first.CompareTo(second) >= 0 ? first : second;

        private static T SumValues<T>(IEnumerable<T> values) where T : INumber<T>
        {
            T total = T.Zero;
            foreach (T value in values)
            {
                total += value;
            }
            return total;
        }

        private interface IIdentifiable
        {
            int Id { get; set; }
        }

        private sealed class Customer : IIdentifiable
        {
            public int Id { get; set; } = 1;
            public string Name { get; set; } = string.Empty;
        }

        private sealed class EntityRepository<T> where T : class, IIdentifiable, new()
        {
            private readonly List<T> _items = new();

            public int Count => _items.Count;

            public T CreateNew() => new T();

            public void Add(T entity) => _items.Add(entity);
        }
    }
}
