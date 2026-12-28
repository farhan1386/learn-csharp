using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns._01_Creational.Day_2_Factory.Interfaces
{
    public interface INotification
    {
        void Send(string recipient, string message);
    }
}
