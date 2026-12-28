using DesignPatterns._01_Creational.Day_5_Builder.Contracts;

namespace DesignPatterns._01_Creational.Day_5_Builder.Interfaces
{
    public interface IOrderBuilder
    {
        IOrderBuilder InitializeOrder(string orderId, string customerId, string sku, int quantity);
        IOrderBuilder ApplyPromoCode(string promoCode);
        IOrderBuilder EnableGiftWrap();
        IOrderBuilder AddDeliveryNotes(string notes);
        OrderManifest Build();
    }
}
