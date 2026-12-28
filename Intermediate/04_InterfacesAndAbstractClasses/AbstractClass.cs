using System.Globalization;

namespace Intermediate._04_InterfacesAndAbstractClasses
{
    public class AbstractClass
    {
        public static void Run()
        {
            var dailyAppointments = new List<DentalProcedure>
            {
                new RoutineCleaning("Dr. Ananya Sharma", needsFluoride: true),
                new RootCanalTreatment("Dr. Farhan Ahmed", affectedCanalCount: 2)
            };

            Console.WriteLine("--- Patient Treatment Processing System ---\n");

            foreach (var appointment in dailyAppointments)
            {
                appointment.PerformFullAppointment();
                Console.WriteLine("\n-------------------------------------------\n");
            }
        }
    }

    public abstract class DentalProcedure
    {
        public string AssignedDentist { get; }
        public abstract decimal BaseCost { get; }

        protected DentalProcedure(string dentistName)
        {
            AssignedDentist = dentistName;
        }

        public void PerformFullAppointment()
        {
            PrepareOperatoryRoom();
            ExecuteClinicalProcedure();
            ProvidePostCareInstructions();
            ProcessBilling();
        }

        private void PrepareOperatoryRoom()
        {
            Console.WriteLine($"[Sterilization] Clinic room sanitized and prepped for {AssignedDentist}.");
        }

        protected abstract void ExecuteClinicalProcedure();

        protected virtual void ProvidePostCareInstructions()
        {
            Console.WriteLine("[Post-Care] Avoid eating or drinking hot beverages for 30 minutes.");
        }

        private void ProcessBilling()
        {
            var indianCulture = new CultureInfo("en-IN");
            Console.WriteLine($"[Billing] Invoice of {BaseCost.ToString("C", indianCulture)} processed.");
        }
    }

    public class RoutineCleaning : DentalProcedure
    {
        public bool NeedsFluorideTreatment { get; }
        public override decimal BaseCost => NeedsFluorideTreatment ? 2000m : 1500m;

        public RoutineCleaning(string dentistName, bool needsFluoride) : base(dentistName)
        {
            NeedsFluorideTreatment = needsFluoride;
        }

        protected override void ExecuteClinicalProcedure()
        {
            Console.WriteLine("[Clinical] Scaling plaque deposits and polishing enamel layers.");

            if (NeedsFluorideTreatment)
            {
                Console.WriteLine("[Clinical] Applied protective topical fluoride varnish layer.");
            }
        }
    }

    public class RootCanalTreatment : DentalProcedure
    {
        public int AffectedCanalCount { get; }
        public override decimal BaseCost => 3500m + (AffectedCanalCount * 1500m);

        public RootCanalTreatment(string dentistName, int affectedCanalCount) : base(dentistName)
        {
            AffectedCanalCount = affectedCanalCount;
        }

        protected override void ExecuteClinicalProcedure()
        {
            Console.WriteLine("[Clinical] Administering local anesthesia block.");
            Console.WriteLine($"[Clinical] Cleaning and shaping {AffectedCanalCount} infected root canals.");
            Console.WriteLine("[Clinical] Sealing canals with biocompatible gutta-percha compound.");
        }

        protected override void ProvidePostCareInstructions()
        {
            Console.WriteLine("[Post-Care] Do not chew on the treated side until the permanent crown is placed.");
        }
    }
}