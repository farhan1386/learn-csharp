using System;
using DesignPatterns._02_Structural.Day_1_Adapter_Pattern.Domain;
using DesignPatterns._02_Structural.Day_1_Adapter_Pattern.Interfaces;

namespace DesignPatterns._02_Structural.Day_1_Adapter_Pattern
{
    public class CheckoutProcessor
    {
        private readonly IPaymentGatewayTarget _paymentGateway;

        public CheckoutProcessor(IPaymentGatewayTarget paymentGateway)
        {
            _paymentGateway = paymentGateway ?? throw new ArgumentNullException(nameof(paymentGateway));
        }

        public void ExecuteCheckout(TransactionRequest request)
        {
            Console.WriteLine($"[Core Platform] Initiating transactional workflow for Order: {request.OrderId}");
            _paymentGateway.ProcessPayment(request);
        }
    }
}