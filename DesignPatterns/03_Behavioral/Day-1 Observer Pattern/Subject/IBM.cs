using System;
using DesignPatterns._03_Behavioral.Day_1_Observer_Pattern.Domain;

namespace DesignPatterns._03_Behavioral.Day_1_Observer_Pattern.Subject
{
    public class IBM : Stock
    {
        public IBM(string symbol, double price): base(symbol, price)
        {
        }
    }
}