using DesignPatterns._01_Creational.Day_3_Factory_Method.Interfaces;

namespace DesignPatterns._01_Creational.Day_3_Factory_Method.ConcreteProducts
{
    public class OrthodonticAppointment : IAppointment
    {
        public void prepareRoom()
        {
            Console.WriteLine("Preparing operatory for orthodontic treatment.");
        }

        public decimal calculateCost()
        {
            decimal baseFee = 200.00m;
            decimal supplies = 75.00m;
            return baseFee + supplies;
        }
    }
}