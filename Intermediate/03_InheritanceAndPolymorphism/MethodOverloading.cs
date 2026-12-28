using System;

namespace Intermediate._03_InheritanceAndPolymorphism
{
    public class MethodOverloading
    {
        public static void Run()
        {
            var invoice = new InvoiceCalculator();

            decimal basicTotal = invoice.CalculateTotal(500.00m);
            Console.WriteLine($"Scenario 1 (Single Item): ?{basicTotal}");

            decimal quantityTotal = invoice.CalculateTotal(120.00m, 5);
            Console.WriteLine($"Scenario 2 (Multiple Items): ?{quantityTotal}");

            decimal promoTotal = invoice.CalculateTotal(120.00m, 5, 50.00m);
            Console.WriteLine($"Scenario 3 (With Flat Promo Code): ?{promoTotal}");

            decimal percentageTotal = invoice.CalculateTotal(1000.00m, 2, "SAVE10");
            Console.WriteLine($"Scenario 4 (With Percentage Coupon): ?{percentageTotal}");

            Console.ReadLine();
        }
    }

    public class InvoiceCalculator
    {
        public decimal CalculateTotal(decimal itemPrice)
        {
            return itemPrice;
        }

        public decimal CalculateTotal(decimal unitPrice, int quantity)
        {
            return unitPrice * quantity;
        }

        public decimal CalculateTotal(decimal unitPrice, int quantity, decimal flatDiscount)
        {
            decimal subtotal = CalculateTotal(unitPrice, quantity);
            return Math.Max(0m, subtotal - flatDiscount);
        }

        public decimal CalculateTotal(decimal unitPrice, int quantity, string couponCode)
        {
            decimal subtotal = CalculateTotal(unitPrice, quantity);

            if (couponCode.Equals("SAVE10", StringComparison.OrdinalIgnoreCase))
            {
                subtotal -= subtotal * 0.10m;
            }

            return subtotal;
        }
    }
}