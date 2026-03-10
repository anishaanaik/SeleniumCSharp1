using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumCSharp1.TestCases
{
    internal class Vehicle : CarAccessSpecifiers
    {
        static void Main(string[] args)
        {
            Vehicle v = new Vehicle();
            Console.WriteLine(v.brand);
           // Console.WriteLine(v.price);//private access modifiers cannot be accessed outside the class
            Console.WriteLine(v.country);//protect can be accessed only by child class
            Console.WriteLine(v.electric);
            //Console.WriteLine(v.color);//default are private
           // v.DefaultMethod();
            v.InternalMethod();
            v.PublicMethod();
           // v.PrivateMethod();
            v.ProtectedMethod();
        }
    }
}
