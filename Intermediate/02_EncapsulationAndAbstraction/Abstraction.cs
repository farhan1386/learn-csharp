using System;

namespace Intermediate._02_EncapsulationAndAbstraction
{
    public class Abstraction
    {
        public static void Run()
        {
            IMessageSender emailSender = new EmailNotification();
            emailSender.SendMessage("Hello Farhan! Welcome to Phase 2.");

            IMessageSender smsSender = new SmsNotification();
            smsSender.SendMessage("Your OTP is 482910.");

            Console.WriteLine();

            PaymentProcessor payment = new UpiPayment();
            payment.ProcessTransaction(1500.00m);

            Console.ReadLine();
        }
    }

    public interface IMessageSender
    {
        void SendMessage(string message);
    }

    public class EmailNotification : IMessageSender
    {
        public void SendMessage(string message)
        {
            Console.WriteLine("[Email Notification] Connecting to SMTP server...");
            Console.WriteLine($"[Email Sent] Content: {message}");
        }
    }

    public class SmsNotification : IMessageSender
    {
        public void SendMessage(string message)
        {
            Console.WriteLine("[SMS Notification] Connecting to telecom gateway...");
            Console.WriteLine($"[SMS Sent] Content: {message}");
        }
    }

    public abstract class PaymentProcessor
    {
        private void ValidateAmount(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Payment amount must be greater than zero.");

            Console.WriteLine($"[System] Validating payment amount: INR {amount:N2}");
        }

        public abstract void ExecutePayment(decimal amount);

        public void ProcessTransaction(decimal amount)
        {
            ValidateAmount(amount);
            ExecutePayment(amount);
        }
    }

    public class UpiPayment : PaymentProcessor
    {
        public override void ExecutePayment(decimal amount)
        {
            Console.WriteLine($"[UPI Payment] Initiating mobile secure gateway transaction of INR {amount:N2}...");
            Console.WriteLine("[Success] Payment captured via Virtual Payment Address (VPA).");
        }
    }
}