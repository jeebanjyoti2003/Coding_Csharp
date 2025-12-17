using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Check_Vowels
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter A string :");
            string input=Console.ReadLine().ToLower();
            int count = 0;

            foreach(char c in input)
            {
                if ("aeiou".Contains(c))
                {
                    count++;
                }
            }
            Console.WriteLine("No of Vowels:"+count);
        }
    }
}
