using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns._01_Creational.Day_3_Factory_Method.Interfaces
{
    public interface IAppointment
    {
        void prepareRoom();
        decimal calculateCost();
    }
}