using System;

namespace Intermediate._05_StaticAndCustomTypes
{
    public class StaticAndSynthesis
    {
        public static void Run()
        {
            Console.WriteLine($"Clinic Name: {DentalClinicRegistry.ClinicName}");
            Console.WriteLine($"Current Active Patient Count: {DentalClinicRegistry.ActivePatientsCount}");

            Console.WriteLine("\n--- Simulating Patient Admissions ---");

            var patient1 = new PatientRecord("Farhan Ahmed");
            var patient2 = new PatientRecord("Anya Sharma");

            Console.WriteLine($"Updated Active Patient Count: {DentalClinicRegistry.ActivePatientsCount}");

            Console.WriteLine("\n--- Using Static Utility Methods ---");

            decimal cashPrice = 2500.00m;
            decimal taxComponent = DentalCalculators.CalculateServiceTax(cashPrice);
            decimal finalInvoice = DentalCalculators.ApplyClinicDiscount(cashPrice, 10m);

            Console.WriteLine($"Base Price: ?{cashPrice:N2}");
            Console.WriteLine($"Tax component (18% GST): ?{taxComponent:N2}");
            Console.WriteLine($"Final Post-Discount Invoice: ?{finalInvoice:N2}");

            Console.ReadLine();
        }
    }

    public class PatientRecord
    {
        public string PatientName { get; set; }

        public PatientRecord(string name)
        {
            PatientName = name;
            DentalClinicRegistry.ActivePatientsCount++;
            Console.WriteLine($"[Registry Office] Created record for: {PatientName}");
        }
    }

    public static class DentalClinicRegistry
    {
        public static string ClinicName { get; set; }
        public static int ActivePatientsCount { get; internal set; }

        static DentalClinicRegistry()
        {
            ClinicName = "Apex Dental & Maxillofacial Care";
            ActivePatientsCount = 0;
            Console.WriteLine("[System Boot] Global Clinic Registry initialized.");
        }
    }

    public static class DentalCalculators
    {
        private const decimal GstRate = 0.18m;

        public static decimal CalculateServiceTax(decimal amount)
        {
            return amount * GstRate;
        }

        public static decimal ApplyClinicDiscount(decimal subtotal, decimal discountPercentage)
        {
            decimal savings = subtotal * (discountPercentage / 100m);
            return subtotal - savings;
        }
    }
}