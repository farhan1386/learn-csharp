using DesignPatterns._01_Creational.Day_4_Abstract_Factory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns._01_Creational.Day_4_Abstract_Factory.ConcreteProducts
{
    public class Ec2ComputeInstance : IComputeInstance
    {
        public void Provision() => Console.WriteLine("[Compute] AWS EC2 Elastic Compute Instance provisioned successfully.");
    }

    public class S3StorageBucket : IStorageBucket
    {
        public void Allocate() => Console.WriteLine("[Storage] AWS S3 Secure Object Storage Bucket allocated.");
    }
}
