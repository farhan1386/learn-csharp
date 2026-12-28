using DesignPatterns._01_Creational.Day_4_Abstract_Factory.Interfaces;

namespace DesignPatterns._01_Creational.Day_4_Abstract_Factory
{
    public class CloudDeploymentOrchestrator
    {
        private readonly IComputeInstance _server;
        private readonly IStorageBucket _storage;

        // Client relies completely on abstract interface definitions, guaranteeing vendor environment safety
        public CloudDeploymentOrchestrator(ICloudResourceFactory cloudFactory)
        {
            _server = cloudFactory.CreateComputeInstance();
            _storage = cloudFactory.CreateStorageBucket();
        }

        public void DeployStack()
        {
            _server.Provision();
            _storage.Allocate();
        }
    }
}
