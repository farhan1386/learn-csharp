using DesignPatterns._02_Structural.Day_1_Adapter_Pattern.Domain;

namespace DesignPatterns._02_Structural.Day_1_Adapter_Pattern.Interfaces
{
    public interface IPaymentGatewayTarget
    {
        void ProcessPayment(TransactionRequest request);
    }
}