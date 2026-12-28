using DesignPatterns._03_Behavioral.Day_1_Observer_Pattern.Domain;
using DesignPatterns._03_Behavioral.Day_1_Observer_Pattern.Interfaces;

namespace DesignPatterns._03_Behavioral.Day_1_Observer_Pattern.Observers
{
    public class Investor : IInvestor
    {
        private string name;
        private Stock stock;

        public Investor(string name)
        {
            this.name = name;
        }

        public void Update(Stock stock)
        {
            Console.WriteLine("Notified {0} of {1}'s change to {2:C}",
                name, stock.Symbol, stock.Price);
        }

        public Stock Stock
        {
            get { return stock; }
            set { stock = value; }
        }
    }
}