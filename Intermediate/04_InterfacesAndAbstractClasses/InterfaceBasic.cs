using System;

namespace Intermediate._04_InterfacesAndAbstractClasses
{
    public class InterfaceBasic
    {
        public static void Run()
        {
            IInsurable treatmentClaim = new DentalProcedureClaim("Root Canal", 4500.00m);
            IInsurable medicineClaim = new PharmacyPrescription("Antibiotics", 650.00m);

            Console.WriteLine("--- Insurance Processing Portal ---\n");

            SubmitClaimToProvider(treatmentClaim);
            Console.WriteLine();
            SubmitClaimToProvider(medicineClaim);

            Console.ReadLine();
        }

        public static void SubmitClaimToProvider(IInsurable insurableItem)
        {
            string systemCode = insurableItem.GetInsuranceCode();
            decimal claimAmount = insurableItem.TotalCost;

            Console.WriteLine($"[Portal] Submitting Claim under Code: {systemCode}");
            Console.WriteLine($"[Portal] Processing structural payout of: ?{claimAmount:N2}");
        }
    }

    public interface IInsurable
    {
        decimal TotalCost { get; set; }
        string GetInsuranceCode();
    }

    public class DentalProcedureClaim : IInsurable
    {
        public string ProcedureName { get; set; }
        public decimal TotalCost { get; set; }

        public DentalProcedureClaim(string name, decimal cost)
        {
            ProcedureName = name;
            TotalCost = cost;
        }

        public string GetInsuranceCode()
        {
            return $"DEN-PROC-{ProcedureName.Replace(" ", "").ToUpper()}";
        }
    }

    public class PharmacyPrescription : IInsurable
    {
        public string MedicineName { get; set; }
        public decimal TotalCost { get; set; }

        public PharmacyPrescription(string name, decimal cost)
        {
            MedicineName = name;
            TotalCost = cost;
        }

        public string GetInsuranceCode()
        {
            return $"PHARMA-RX-{MedicineName.ToUpper()}";
        }
    }
}