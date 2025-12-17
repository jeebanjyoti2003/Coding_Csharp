using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class SumOfDigit
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number:");
            int num = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            while (num > 0)
            {
                {

                    int rem = num % 10;
                    sum += rem;
                    num /= 10;
                }
            }
            Console.WriteLine("Sum Of Digit Is:"+sum);  
        }
    }
}
