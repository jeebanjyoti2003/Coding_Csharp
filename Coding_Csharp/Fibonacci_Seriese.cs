using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Fibonacci_Seriese
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number for nth fibonacci series:");
            int num=int.Parse(Console.ReadLine());
            int first = 0, second = 1, next;
            Console.WriteLine("Fibonacci series");
            for (int i = 0; i < num; i++)
            {
                Console.WriteLine(first +" ");
                next = first + second;
                first=second;
                second=next;
            }
        }
    }
}
