using System;

namespace Intermediate._01_ClassesAndObjects
{
    public class Constructors
    {
        public static void Run()
        {
            var defaultServer = new CloudServer();
            var namedServer = new CloudServer("STAGING-API-01");
            var productionServer = new CloudServer("PROD-DB-01", "10.0.0.4");
            var backupServer = new CloudServer(productionServer);

            CloudUtility.LogSystemStatus();

            Console.WriteLine($"\nDefault Machine   : {defaultServer.ServerName} ({defaultServer.IpAddress})");
            Console.WriteLine($"Staging Machine   : {namedServer.ServerName} ({namedServer.IpAddress})");
            Console.WriteLine($"Active Production : {productionServer.ServerName} ({productionServer.IpAddress})");
            Console.WriteLine($"Redundant Backup  : {backupServer.ServerName} ({backupServer.IpAddress})");

            Console.ReadLine();
        }
    }

    public class CloudServer
    {
        public string ServerName { get; set; }
        public string IpAddress { get; set; }

        // 1. Static Constructor: Runs once automatically before any instance is created or static member is accessed
        static CloudServer()
        {
            Console.WriteLine("[Type 1: Static Constructor] Cloud runtime configuration loaded mapping virtual switches.");
        }

        // 2. Default (Parameterless) Constructor: Initializes an object with default values
        public CloudServer()
        {
            ServerName = "SANDBOX-VM";
            IpAddress = "127.0.0.1";
            Console.WriteLine("[Type 2: Default Constructor] Provisioned basic local sandbox instance.");
        }

        // Constructor Chaining (: this): Calls another constructor in the same class to avoid duplicate code
        public CloudServer(string serverName) : this(serverName, "192.168.1.10")
        {
        }

        // 3. Parameterized Constructor: Initializes an object using passed arguments
        public CloudServer(string serverName, string ipAddress)
        {
            ServerName = serverName;
            IpAddress = ipAddress;
            Console.WriteLine($"[Type 3: Parameterized Constructor] Provisioned physical nodegroup node: {ServerName}.");
        }

        // 4. Copy Constructor: Creates a new object by copying data from an existing object
        public CloudServer(CloudServer sourceServer)
        {
            ServerName = $"{sourceServer.ServerName}-REPLICA";
            IpAddress = sourceServer.IpAddress;
            Console.WriteLine($"[Type 4: Copy Constructor] Cloned configuration cluster link from: {sourceServer.ServerName}.");
        }
    }

    public class CloudUtility
    {
        // 5. Private Constructor: Prevents external instantiation (commonly used for utility/singleton classes)
        private CloudUtility() { }

        public static void LogSystemStatus()
        {
            Console.WriteLine("[Type 5: Private Constructor] Telemetry packet transmitted via static utility methods.");
        }
    }
}