using DesignPatterns._02_Structural.Day_1_Adapter_Pattern.Enums;

namespace DesignPatterns._02_Structural.Day_1_Adapter_Pattern.Domain
{
    public class TransactionRequest
    {
        public string? OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public Currency Currency { get; set; }
    }
}