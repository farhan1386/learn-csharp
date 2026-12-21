using System;

namespace Intermediate._04_InterfacesAndAbstractClasses
{
    public class CompositionOverInheritance
    {
        public static void Run()
        {
            var checkoutService = new AppointmentCheckoutService(
                new UpiBillingGateway(),
                new WhatsAppReceiptNotifier()
            );

            checkoutService.CompleteCheckout("Farhan Ahmed", 3500.00m);

            Console.ReadLine();
        }
    }

    public interface IBillingGateway
    {
        bool Charge(string patientName, decimal amount);
    }

    public interface IReceiptNotifier
    {
        void SendReceipt(string patientName, decimal amount);
    }

    public class UpiBillingGateway : IBillingGateway
    {
        public bool Charge(string patientName, decimal amount)
        {
            Console.WriteLine($"[UPI Billing] Collected INR {amount:N2} from {patientName}.");
            return true;
        }
    }

    public class WhatsAppReceiptNotifier : IReceiptNotifier
    {
        public void SendReceipt(string patientName, decimal amount)
        {
            Console.WriteLine($"[WhatsApp] Sent digital PDF receipt (INR {amount:N2}) to {patientName}.");
        }
    }

    public class AppointmentCheckoutService
    {
        private readonly IBillingGateway _billingGateway;
        private readonly IReceiptNotifier _receiptNotifier;

        public AppointmentCheckoutService(IBillingGateway billingGateway, IReceiptNotifier receiptNotifier)
        {
            _billingGateway = billingGateway;
            _receiptNotifier = receiptNotifier;
        }

        public void CompleteCheckout(string patientName, decimal amount)
        {
            Console.WriteLine($"--- Processing Checkout for {patientName} ---");

            if (_billingGateway.Charge(patientName, amount))
            {
                _receiptNotifier.SendReceipt(patientName, amount);
            }
        }
    }
}
