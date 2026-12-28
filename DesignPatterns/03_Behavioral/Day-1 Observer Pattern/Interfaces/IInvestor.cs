using DesignPatterns._03_Behavioral.Day_1_Observer_Pattern.Domain;

namespace DesignPatterns._03_Behavioral.Day_1_Observer_Pattern.Interfaces
{
    public interface IInvestor
    {
        void Update(Stock stock);
    }
}