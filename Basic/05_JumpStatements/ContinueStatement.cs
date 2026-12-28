using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._05_JumpStatements
{
    public class ContinueStatement
    {
        public static void Run()
        {
            for (int i = 1; i <= 10; i++)
            {
                if (i == 5)
                {
                    continue; 
                }
                Console.WriteLine(i);
            }
        }
    }
}