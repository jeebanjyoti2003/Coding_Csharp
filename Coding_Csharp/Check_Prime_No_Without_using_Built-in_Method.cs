using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Check_Prime_No_Without_using_Built_in_Method
    {
        public static void Main(String[] args)
        {
            Console.WriteLine("Enter a number to check prime or not");
            int input = Convert.ToInt32(Console.ReadLine());

            bool prime = true;

            if (input < 2)
            {
                prime = false;
            }
            for (int i = 2; i <= input / 2; i++)
            {
                if (input % i == 0)
                {
                    prime = false;
                    break;
                }
            }
            if (prime) { Console.WriteLine("prime number"); }
            else { Console.WriteLine("not a prime number"); }
        }
    }
}
