using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumCSharp1.TestCases
{
    internal class CallByRef
    {
        public static void CallByRefe(ref int num)
        {
            num = 10;
            Console.WriteLine(num);
        }
        public static void Main(string[] args)
        {
            int num = 5;

           
            Console.WriteLine("Before call by ref:" + num);
            CallByRefe(ref num);
            Console.WriteLine("After call by ref:" + num);

        }
    }
}
