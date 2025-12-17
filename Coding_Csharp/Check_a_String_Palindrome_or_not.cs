using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Check_a_String_Palindrome_or_not
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a string to check Palindrome or not:");
            string input = Console.ReadLine();
            string reverse = "";
            for(int i=input.Length-1;i>=0;i--)
            {
                reverse += input[i];
            }
            if(reverse == input)
            {
                Console.WriteLine($"{input} is a Palindrome String.");
            }
            else
            {
                Console.WriteLine($"{input} is not a Palindrome string.");

            }
            Console.ReadKey();
        }
    }
}
