using DesignPatterns._02_Structural.Day_1_Adapter_Pattern.Adaptee;
using DesignPatterns._02_Structural.Day_1_Adapter_Pattern.Adapter;
using DesignPatterns._02_Structural.Day_1_Adapter_Pattern.Domain;
using DesignPatterns._02_Structural.Day_1_Adapter_Pattern.Enums;
using DesignPatterns._02_Structural.Day_1_Adapter_Pattern.Interfaces;

namespace DesignPatterns._02_Structural.Day_1_Adapter_Pattern
{
    public class Adapter_Pattern
    {
        public static void Run()
        {
            Console.WriteLine("Executing decoupled e-commerce workflow:");

            AdvancedPaymentSDK thirdPartySDK = new AdvancedPaymentSDK();
            IPaymentGatewayTarget adapterLayer = new PaymentSDKAdapter(thirdPartySDK);

            CheckoutProcessor platform = new CheckoutProcessor(adapterLayer);

            TransactionRequest standardOrder = new TransactionRequest
            {
                OrderId = "ORD-99542",
                TotalAmount = 79.99m,
                Currency = Currency.USD
            };

            platform.ExecuteCheckout(standardOrder);
        }
    }
}