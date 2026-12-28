using System;
using System.Collections.Generic;

namespace DesignPatterns._01_Creational.Day_1_Singleton
{
    public class Singleton_Violation
    {
        public static void Run()
        {
            UncontrolledLoadBalancer b1 = new UncontrolledLoadBalancer();
            UncontrolledLoadBalancer b2 = new UncontrolledLoadBalancer();
            UncontrolledLoadBalancer b3 = new UncontrolledLoadBalancer();
            UncontrolledLoadBalancer b4 = new UncontrolledLoadBalancer();

            if (b1 != b2 || b2 != b3 || b3 != b4)
            {
                Console.WriteLine("Violation Detected: Multiple distinct instances created in memory!\n");
            }

            for (int i = 0; i < 15; i++)
            {
                UncontrolledLoadBalancer instantBalancer = new UncontrolledLoadBalancer();
                string server = instantBalancer.Server;
                Console.WriteLine($"Dispatch Request to: {server} (Using short-lived instance)");
            }
        }
    }

    public class UncontrolledLoadBalancer
    {
        private readonly List<string> _servers = new();
        private readonly Random _random = new();

        public UncontrolledLoadBalancer()
        {
            _servers.Add("ServerI");
            _servers.Add("ServerII");
            _servers.Add("ServerIII");
            _servers.Add("ServerIV");
            _servers.Add("ServerV");
        }

        public string Server
        {
            get
            {
                int r = _random.Next(_servers.Count);
                return _servers[r];
            }
        }
    }
}