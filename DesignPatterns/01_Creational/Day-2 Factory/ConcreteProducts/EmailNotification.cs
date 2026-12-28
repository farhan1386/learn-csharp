using DesignPatterns._01_Creational.Day_2_Factory.Interfaces;

namespace DesignPatterns._01_Creational.Day_2_Factory.ConcreteProducts
{
    public class EmailNotification : INotification
    {
        public void Send(string recipient, string message)
        {
            Console.WriteLine($"Sending Email to {recipient}: {message}");
        }
    }
}