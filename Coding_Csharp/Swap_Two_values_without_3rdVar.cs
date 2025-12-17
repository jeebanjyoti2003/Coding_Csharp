using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Swap_Two_values_without_3rdVar
    {
        public static void Main(string[] args)
        {
            int a = 23;
            int b = 65;

            Console.WriteLine("Before Swaping values are : " + a + " " + b);

            a = a + b;
            b = a - b;
            a = a - b;

            Console.WriteLine("After Swaping Values are : " + a + " " + b);

        }
    }
}
