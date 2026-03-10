using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumCSharp1.TestCases
{
    internal class MethodEvenNot
    {
        public bool CheckEvenOrNot(int num)
        {
            if (num % 2 == 0)
                return true;
            else
                return false;
        }
        public void PrintEvenOrOdd(int num)
        {
            bool result = CheckEvenOrNot(num);
            if (result)
                Console.WriteLine($"{num} is Even");
            else
                Console.WriteLine($"{num} is Odd");
        }
        static void Main(String[] args)
        {
            MethodEvenNot men = new MethodEvenNot();
            men.PrintEvenOrOdd(80);
        }
    }
}
