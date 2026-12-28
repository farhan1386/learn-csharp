namespace DesignPatterns._03_Behavioral.Day_1_Observer_Pattern.Interfaces
{
    public interface IStockObserver
    {
        void OnStockLow(string productName, int currentQuantity);
    }
}