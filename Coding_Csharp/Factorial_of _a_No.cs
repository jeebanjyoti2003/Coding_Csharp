using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Factorial_of__a_No
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number:");
            int num =int.Parse(Console.ReadLine());
            long Fact = 1;

            for (int i = 1; i <= num; i++)
            {
                Fact = Fact * i;
            }
            Console.WriteLine(Fact);
        }
    }
}
