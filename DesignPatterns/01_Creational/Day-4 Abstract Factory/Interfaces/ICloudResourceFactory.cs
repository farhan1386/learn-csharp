using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns._01_Creational.Day_4_Abstract_Factory.Interfaces
{
    public interface ICloudResourceFactory
    {
        IComputeInstance CreateComputeInstance();
        IStorageBucket CreateStorageBucket();
    }
}
