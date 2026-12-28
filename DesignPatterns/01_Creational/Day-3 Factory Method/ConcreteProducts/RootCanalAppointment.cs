using DesignPatterns._01_Creational.Day_3_Factory_Method.Interfaces;

namespace DesignPatterns._01_Creational.Day_3_Factory_Method.ConcreteProducts
{
    public class RootCanalAppointment : IAppointment
    {
        public void prepareRoom()
        {
            Console.WriteLine("Preparing operatory for root canal.");
        }

        public decimal calculateCost()
        {
            decimal baseFee = 350.00m;
            decimal supplies = 45.00m;
            return baseFee + supplies;
        }
    }
}