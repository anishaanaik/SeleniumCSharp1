using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumCSharp1.TestCases
{
    public class Car
    {
        string Color;
        string Brand;
        public void Break()
        {
            Console.WriteLine("Car is applying breaks");
        }
        public void Accelerate()
        {
            Console.WriteLine("Car is accelerating");
        }
        static void Main(string[] args)
        {
            Car car = new Car();
            car.Color = "Red";
            car.Brand = "BMW";
            car.Break();
            car.Accelerate();
        }

    }
}
