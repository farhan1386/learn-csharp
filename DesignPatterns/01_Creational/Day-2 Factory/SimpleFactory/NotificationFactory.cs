using DesignPatterns._01_Creational.Day_2_Factory.Enums;
using DesignPatterns._01_Creational.Day_2_Factory.Interfaces;
using DesignPatterns._01_Creational.Day_2_Factory.ConcreteProducts;

namespace DesignPatterns._01_Creational.Day_2_Factory.SimpleFactory
{
    public static class NotificationFactory
    {
        public static INotification CreateNotification(NotificationChannel channel)
        {
            switch (channel)
            {
                case NotificationChannel.Email:
                    return new EmailNotification();
                case NotificationChannel.Sms:
                    return new SmsNotification();
                case NotificationChannel.Push:
                    return new PushNotification();
                case NotificationChannel.WhatsApp:
                    return new WhatsAppNotification();
                default:
                    throw new ArgumentException("Invalid notification channel");
            }
        }
    }
}
