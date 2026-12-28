using DesignPatterns._01_Creational.Day_2_Factory.Enums;
using DesignPatterns._01_Creational.Day_2_Factory.Interfaces;
using DesignPatterns._01_Creational.Day_2_Factory.SimpleFactory;

namespace DesignPatterns._01_Creational.Day_2_Factory
{
    public static class Simple_Factory
    {
        public static void Run()
        {
            INotification notification = NotificationFactory.CreateNotification(NotificationChannel.Email);
            notification.Send("user@example.com", "Hello, this is a emailnotificationtest message.");
            Console.ReadLine();
        }
    }
}