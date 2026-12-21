using System;

namespace Intermediate._05_StaticAndCustomTypes
{
    public class Records
    {
        public static void Run()
        {
            var invoice1 = new DentalInvoice("INV-101", "Farhan Ahmed", "Root Canal", 4500.00m);
            var invoice2 = new DentalInvoice("INV-101", "Farhan Ahmed", "Root Canal", 4500.00m);

            Console.WriteLine("--- Modern C# Records ---");
            Console.WriteLine(invoice1);
            Console.WriteLine($"Are invoice1 and invoice2 equal? {invoice1 == invoice2}");

            var discountedInvoice = invoice1 with { TotalAmount = 4000.00m };
            Console.WriteLine($"Original Invoice  : INR {invoice1.TotalAmount:N2}");
            Console.WriteLine($"Discounted Invoice: INR {discountedInvoice.TotalAmount:N2}");

            Console.ReadLine();
        }
    }

    public record DentalInvoice(string InvoiceId, string PatientName, string Procedure, decimal TotalAmount);
}