using DesignPatterns._01_Creational.Day_4_Abstract_Factory.ConcreteProducts;
using DesignPatterns._01_Creational.Day_4_Abstract_Factory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns._01_Creational.Day_4_Abstract_Factory.ConcreteFactories
{
    public class AWSResourceFactory : ICloudResourceFactory
    {
        public IComputeInstance CreateComputeInstance()
        {
            return new Ec2ComputeInstance();
        }

        public IStorageBucket CreateStorageBucket()
        {
            return new S3StorageBucket();
        }
    }
}
