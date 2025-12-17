using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class CountOccrenceOfChar
    {
        public static void CountOccerence(string input)
        {
            string Input = input.ToLower();
            Dictionary<char,int> Dict=new Dictionary<char,int>();
            foreach(char c in Input)
            {
                Dict.TryGetValue(c, out int value);
                Dict[c]=value+1;
            }
            Console.WriteLine("The Occurence Of each charactor is :");
            foreach(var x in Dict)
            {
                Console.WriteLine($"{x.Key}={x.Value}");
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a String to count each Character Occurence :");
            string input = Console.ReadLine();
            CountOccerence(input);
        }
    }
}
