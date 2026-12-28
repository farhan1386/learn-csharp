using System;

namespace Intermediate._03_InheritanceAndPolymorphism
{
    public class MethodHiding
    {
        public static void Run()
        {
            DentalConsultation baseRef = new SpecialistConsultation();
            SpecialistConsultation derivedRef = new SpecialistConsultation();

            Console.WriteLine("--- Method Overriding (virtual / override) ---");
            Console.WriteLine($"Base Reference Fee   : INR {baseRef.GetConsultationFee():N2}");
            Console.WriteLine($"Derived Reference Fee: INR {derivedRef.GetConsultationFee():N2}");

            Console.WriteLine("\n--- Method Hiding ('new' keyword) ---");
            baseRef.PrintPolicy();
            derivedRef.PrintPolicy();

            Console.ReadLine();
        }
    }

    public class DentalConsultation
    {
        public virtual decimal GetConsultationFee() => 500.00m;

        public void PrintPolicy()
        {
            Console.WriteLine("[Standard Policy] Follow-up visit free within 7 days.");
        }
    }

    public class SpecialistConsultation : DentalConsultation
    {
        public override decimal GetConsultationFee() => 1200.00m;

        public new void PrintPolicy()
        {
            Console.WriteLine("[Specialist Policy] X-ray and digital scan included in first visit.");
        }
    }
}