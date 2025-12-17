using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter a number to print nth prime number ");
            int input = Convert.ToInt32(Console.ReadLine());
            int count = 0;
            int num = 2;
            while (count <= input)
            {
                if (Isprime(num))
                {
                    Console.WriteLine(num);
                    count++;
                }
                num++;
            }
        }
        public static bool Isprime(int num)
        {
            for (int i = 2; i < num; i++)
            {
                {
                    if (num % i == 0)
                    {
                        return false;
                    }
                }

            }
            return true;
        }
    }
}
