using System;
using System.Collections.Generic;

namespace Advanced._03_GenericsAndLinearStructures
{
    public class VarianceInOut
    {
        public static void Run()
        {
            Console.WriteLine("--- Covariance (out) & Contravariance (in) Demo ---\n");

            IProducer<CardPayment> cardProducer = new CardPaymentProducer();
            IProducer<Payment> generalProducer = cardProducer;
            Payment produced = generalProducer.Produce();
            Console.WriteLine($"Covariant (out T) produced: {produced.GetType().Name} for {produced.Amount:N2}");

            IConsumer<Payment> auditLogger = new PaymentAuditLogger();
            IConsumer<CardPayment> cardLogger = auditLogger;
            cardLogger.Consume(new CardPayment(4500m, "4242"));
        }

        private record Payment(decimal Amount);
        private record CardPayment(decimal Amount, string Last4) : Payment(Amount);

        private interface IProducer<out T>
        {
            T Produce();
        }

        private interface IConsumer<in T>
        {
            void Consume(T item);
        }

        private sealed class CardPaymentProducer : IProducer<CardPayment>
        {
            public CardPayment Produce() => new(1999.00m, "8811");
        }

        private sealed class PaymentAuditLogger : IConsumer<Payment>
        {
            public void Consume(Payment item)
                => Console.WriteLine($"Contravariant (in T) logged payment of {item.Amount:N2}");
        }
    }
}
