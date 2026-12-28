using System;

namespace Intermediate._03_InheritanceAndPolymorphism
{
    public class MethodOverriding
    {
        public static void Run()
        {
            ShippingProvider standardDelivery = new ShippingProvider();
            ShippingProvider expressDelivery = new ExpressShipping();
            ShippingProvider droneDelivery = new DroneShipping();

            Console.WriteLine($"Standard cost (10kg): ?{standardDelivery.CalculateCost(10)}");
            Console.WriteLine($"Express cost (10kg):  ?{expressDelivery.CalculateCost(10)}");
            Console.WriteLine($"Drone cost (10kg):    ?{droneDelivery.CalculateCost(10)}");

            Console.ReadLine();
        }
    }

    public class ShippingProvider
    {
        public virtual decimal CalculateCost(double weightInKg)
        {
            return (decimal)weightInKg * 50m;
        }
    }

    public class ExpressShipping : ShippingProvider
    {
        public override decimal CalculateCost(double weightInKg)
        {
            return (base.CalculateCost(weightInKg) * 2) + 150m;
        }
    }

    public class DroneShipping : ShippingProvider
    {
        public override decimal CalculateCost(double weightInKg)
        {
            return 500.00m;
        }
    }
}