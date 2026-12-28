using DesignPatterns._01_Creational.Day_2_Factory.Interfaces;

namespace DesignPatterns._01_Creational.Day_2_Factory.ConcreteProducts
{
    public class PushNotification : INotification
    {
        public void Send(string recipient, string message)
        {
            Console.WriteLine($"Sending Push Notification to {recipient}: {message}");
        }
    }
}