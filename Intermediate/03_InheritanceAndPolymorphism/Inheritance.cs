using System;

namespace Intermediate._03_InheritanceAndPolymorphism
{
    public class Inheritance
    {
        public static void Run()
        {
            var smsAlert = new SmsNotification
            {
                RecipientId = "USER_9923",
                MessageBody = "Your OTP is 4821",
                PhoneNumber = "+919876543210"
            };

            if (smsAlert.IsValidNotification())
            {
                smsAlert.SendSmsThroughGateway();
            }

            Console.ReadLine();
        }
    }

    public class Notification
    {
        public required string RecipientId { get; set; }
        public required string MessageBody { get; set; }

        public bool IsValidNotification()
        {
            return !string.IsNullOrWhiteSpace(RecipientId) && !string.IsNullOrWhiteSpace(MessageBody);
        }
    }

    public sealed class SmsNotification : Notification
    {
        public required string PhoneNumber { get; set; }

        public void SendSmsThroughGateway()
        {
            Console.WriteLine("[Gateway] Routing SMS payload to mobile operator...");
            Console.WriteLine($"[Sent SMS] Destination: {PhoneNumber} | Text: \"{MessageBody}\"");
        }
    }
}