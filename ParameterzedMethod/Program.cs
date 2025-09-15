using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParameterzedMethod
{
    /*
     * While defining a method if we have declared parameters which is called
     * as Parameterized method.
     * 
     * When we will go for parameterized method?
     * According to requirement whenever a method is require 
     * some value for its functionality then we will go for
     * parameterized method.
     * 
     * ex:internal void Add(int a,int b)
     * {
     * int c=a+b;
     * Console.WriteLine(c);
     * }
     * 
     * WAP to sum 2 numbers using parameterized method
     */
    class myclass
    {
        internal void Add(int a, int b)
        {
            int c=a + b;
            Console.WriteLine("sum is "+c);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj=new myclass();
            obj.Add(100, 200);
        }
    }
}
