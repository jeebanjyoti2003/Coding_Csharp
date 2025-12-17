using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Reverse_String
    {
        static void Main(string[] args)
        {
            String input = "Jeeban Jyoti";
            string reverse = "";

            for(int i=input.Length-1; i>=0; i--)
            {
                reverse = reverse + input[i];
            }
            Console.WriteLine(reverse);
        }
    }
}
