using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumCSharp1.TestCases
{
    public class Section2
    {
        //public static void Main(string[] args)
        //{
        //Random rand=new Random();
        //int num=rand.Next(20);
        //if (num == 0)
        //    Console.WriteLine($"{num} is zero");
        //else if (num < 10)
        //    Console.WriteLine($"{num} less than 10");
        //else
        //    Console.WriteLine($"{num} greater than 10");


        //switch (num)
        //{
        //    case 0:
        //        Console.WriteLine($"{num} is zerooo");
        //        break;
        //    case 1:
        //        Console.WriteLine($"{num} is one");
        //        break;
        //    case 2:
        //        Console.WriteLine($"{num} is two");
        //        break;
        //    default:
        //        Console.WriteLine($"{num} greater than two");
        //        break;
        //}

        //int count = 1;
        //while(count<=10)
        //{
        //    Console.WriteLine(count);
        //    count++;
        //}

        //int[] a = new int[5];
        //for (int i = 0; i < a.Length; i++)
        //{
        //    a[i] = rand.Next(8, 20);
        //    Console.WriteLine(a[i]);
        //}
        //Console.WriteLine("-------------------");
        //foreach (int b in a)
        //{
        //    Console.WriteLine(b);
        //}

        //int[,] a=new int[2,3];
        //a[0, 0] = 1;
        //a[0, 1] = 2;
        //a[0, 2]= 3;
        //a[1, 0] = 4;
        //a[1, 1]= 5;
        //a[1, 2]= 6;
        //Console.WriteLine(a[0,1]);
        //Console.WriteLine(a.GetLength(0));
        //for(int i=0;i<a.GetLength(0);i++)
        //{
        //    for(int j=0;j<a.GetLength(1);j++)
        //    {
        //        Console.Write(a[i,j]+" ");
        //    }
        //    Console.WriteLine();
        //}

        //int[,,] a = new int[2, 3, 4];
        //Random rand= new Random();
        //for (int i = 0; i < a.GetLength(0); i++)
        //{
        //    for(int j = 0; j < a.GetLength(1); j++)
        //    {
        //        for(int k=0; k < a.GetLength(2); k++)
        //        {
        //            a[i, j, k] = rand.Next(1, 9);
        //            Console.Write(a[i,j,k]+" ");
        //        }
        //        Console.WriteLine();
        //    }
        //    Console.WriteLine();
        //}


        //  }


        //public static void CallByValue(int num)
        //{
        //    num = 10;
        //    Console.WriteLine(num);
        //}
        public static void CallByRef(ref int num)
        {
            num = 10;
            Console.WriteLine(num);
        }
        public static void Main(string[] args)
        {
            int num = 5;

            //Console.WriteLine("Before call by value:" + num);
            //CallByValue(num);
            //Console.WriteLine("After call by value:" + num);
            Console.WriteLine("Before call by ref:" + num);
            CallByRef(ref num);
            Console.WriteLine("After call by ref:" + num);

        }

    }
}
