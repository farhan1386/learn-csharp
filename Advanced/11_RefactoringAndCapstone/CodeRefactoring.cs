using System;
using System.Collections.Generic;
using System.Linq;

namespace Advanced._11_RefactoringAndCapstone
{
    public class CodeRefactoring
    {
        public static void Run()
        {
            var orders = new List<Order>
            {
                new("ORD-101", "Gold", 12000m, IsCancelled: false),
                new("ORD-102", "Silver", 4500m, IsCancelled: false),
                new("ORD-103", "Gold", 8000m, IsCancelled: true),
                new("ORD-104", "Standard", 2500m, IsCancelled: false)
            };

            decimal legacyTotal = CalculateTotalLegacy(orders);
            decimal refactoredTotal = CalculateTotalRefactored(orders);

            Console.WriteLine($"Legacy Total     : {legacyTotal:N2}");
            Console.WriteLine($"Refactored Total : {refactoredTotal:N2}");
        }

        private static decimal CalculateTotalLegacy(List<Order> orders)
        {
            decimal total = 0m;
            if (orders != null)
            {
                for (int i = 0; i < orders.Count; i++)
                {
                    var order = orders[i];
                    if (!order.IsCancelled)
                    {
                        decimal discount = 0m;
                        if (order.CustomerTier == "Gold")
                        {
                            discount = 0.15m;
                        }
                        else if (order.CustomerTier == "Silver")
                        {
                            discount = 0.10m;
                        }

                        decimal finalPrice = order.Amount - (order.Amount * discount);
                        total += finalPrice;
                    }
                }
            }
            return total;
        }

        private static decimal CalculateTotalRefactored(IEnumerable<Order> orders)
        {
            ArgumentNullException.ThrowIfNull(orders);

            return orders
                .Where(order => !order.IsCancelled)
                .Sum(ApplyTierDiscount);
        }

        private static decimal ApplyTierDiscount(Order order)
        {
            decimal discountRate = order.CustomerTier switch
            {
                "Gold" => 0.15m,
                "Silver" => 0.10m,
                _ => 0m
            };

            return order.Amount * (1m - discountRate);
        }

        private record Order(string Id, string CustomerTier, decimal Amount, bool IsCancelled);
    }
}