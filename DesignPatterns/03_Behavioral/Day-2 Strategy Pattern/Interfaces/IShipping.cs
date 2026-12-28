using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns._03_Behavioral.Day_2_Strategy_Pattern.Interfaces
{
    public interface IShipping
    {
        decimal CalculateCost(double packageWeightKg);
    }
}
