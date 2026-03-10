using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumCSharp1.TestCases
{
    internal class TestClass
    {
        public void testMethod()
        {
            Console.WriteLine("Inside test method");
        }
        public static void Main(string[] args)
        {
            TestClass tc = new TestClass();
            tc.testMethod();

        }
        
    }
}
