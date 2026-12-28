using DesignPatterns._01_Creational.Day_3_Factory_Method.Interfaces;

namespace DesignPatterns._01_Creational.Day_3_Factory_Method.ConcreteProducts
{
    public class CheckupAppointment : IAppointment
    {
        public void prepareRoom()
        {
            Console.WriteLine("Preparing exam room for checkup.");
        }

        public decimal calculateCost()
        {
            decimal baseFee = 50.00m;
            decimal supplies = 9.99m;
            return baseFee + supplies;
        }
    }
}