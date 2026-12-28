using DesignPatterns._01_Creational.Day_4_Abstract_Factory.ConcreteFactories;
using DesignPatterns._01_Creational.Day_4_Abstract_Factory.Interfaces;

namespace DesignPatterns._01_Creational.Day_4_Abstract_Factory
{
    public static class Abstract_Factory
    {
        public static void Run()
        {
            ICloudResourceFactory factory;
            CloudDeploymentOrchestrator orchestrator;

            Console.WriteLine("--- Initializing Automated Cloud Environment Provisioning Engine ---");

            // 1. Build and configure an AWS environment stack using its concrete vendor family factory
            Console.WriteLine("\n[Orchestration] Loading Amazon Web Services (AWS) Target Profiles:");
            factory = new AWSResourceFactory();
            orchestrator = new CloudDeploymentOrchestrator(factory);
            orchestrator.DeployStack();

            // 2. Build and configure an Azure environment stack using its concrete vendor family factory
            Console.WriteLine("\n[Orchestration] Loading Microsoft Azure Target Profiles:");
            factory = new AzureResourceFactory();
            orchestrator = new CloudDeploymentOrchestrator(factory);
            orchestrator.DeployStack();

            Console.ReadLine();
        }
    }
}
