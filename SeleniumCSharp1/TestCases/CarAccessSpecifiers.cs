using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumCSharp1.TestCases
{
    internal class CarAccessSpecifiers
    {
        public string brand = "BMW";
        private int price = 34677888;
        protected string country = "India";
        internal bool electric = true;
        string color = "red";

        void DefaultMethod()
        {
            Console.WriteLine("Default method");
        }
        public void PublicMethod()
        {
            Console.WriteLine("Public method");
        }
        private void PrivateMethod()
        {
            Console.WriteLine("Private Method");
        }
        protected void ProtectedMethod()
        {
            Console.WriteLine("Protected method");
        }
        internal void InternalMethod()
        {
            Console.WriteLine("Internal method");
        }
        static void Main(string[] args)
        {
            CarAccessSpecifiers cas=new CarAccessSpecifiers();
            Console.WriteLine(cas.brand);
            //Console.WriteLine(cas.price);//private access modifiers cannot be accessed outside the class
           // Console.WriteLine(cas.country);//protect can be accessed only by child class
            Console.WriteLine(cas.electric);
           // Console.WriteLine(cas.color);//default are private
            //cas.DefaultMethod();
            cas.InternalMethod();
            cas.PublicMethod();
           // cas.PrivateMethod();
            cas.ProtectedMethod();
        }
    }
}
