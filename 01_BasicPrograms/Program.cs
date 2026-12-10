using _01_BasicPrograms.Day01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_BasicPrograms
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ReverseString obj=new ReverseString();
            string result = obj.Reverse("Hello");
            Console.WriteLine(result);
            Console.ReadLine();
        }
    }
}
