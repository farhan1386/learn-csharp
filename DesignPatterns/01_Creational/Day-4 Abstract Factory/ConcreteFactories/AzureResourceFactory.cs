using DesignPatterns._01_Creational.Day_4_Abstract_Factory.ConcreteProducts;
using DesignPatterns._01_Creational.Day_4_Abstract_Factory.Interfaces;

namespace DesignPatterns._01_Creational.Day_4_Abstract_Factory.ConcreteFactories
{
    public class AzureResourceFactory : ICloudResourceFactory
    {
        public IComputeInstance CreateComputeInstance()
        {
            return new VmComputeInstance();
        }

        public IStorageBucket CreateStorageBucket()
        {
            return new BlobStorageBucket();
        }
    }
}
