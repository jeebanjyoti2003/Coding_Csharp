using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Print_nth_PrimeNumber
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter How many Prime no to print :");
            int input = int.Parse(Console.ReadLine());
            int count = 0;
            int num = 2;

            while (count < input)
            {
                if (isprime(num))
                {
                    Console.WriteLine(num+" ");
                    count++;
                }
                num++;
            }
        }

        public static bool isprime(int num)
        {
            for(int i = 2;i<=Math.Sqrt(num);i++)
            {
                if(num % i == 0)
                {
                    return false;
                }
            } 
            return true;
        }
    }
}
