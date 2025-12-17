using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Check_PrimeNo
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number :");
            int num = Convert.ToInt32(Console.ReadLine());
            bool isprime = true;

            if (num < 2)
            {
                isprime = false;
            }
            else
            {
                for (int i = 2; i <= Math.Sqrt(num); i++)
                {

                    if (num % i == 0)
                    {
                        isprime = false;
                        break;
                    }
                }
            }

            Console.WriteLine(isprime?"Prime Number" :"Not a Prime Number");
        }
    }
}
