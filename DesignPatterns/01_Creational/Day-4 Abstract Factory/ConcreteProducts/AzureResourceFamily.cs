using DesignPatterns._01_Creational.Day_4_Abstract_Factory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns._01_Creational.Day_4_Abstract_Factory.ConcreteProducts
{
    public class VmComputeInstance : IComputeInstance
    {
        public void Provision() => Console.WriteLine("[Compute] Azure Enterprise Virtual Machine scale set provisioned.");
    }

    public class BlobStorageBucket : IStorageBucket
    {
        public void Allocate() => Console.WriteLine("[Storage] Azure Blob Binary Object Storage Container allocated.");
    }
}
