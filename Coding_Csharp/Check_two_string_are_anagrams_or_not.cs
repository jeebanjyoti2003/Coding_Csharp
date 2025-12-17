using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Check_two_string_are_anagrams_or_not
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the 1st String to check Anagrams");
            string str1=Console.ReadLine();
            Console.WriteLine("Enter the 2nd String to check Anagrams");
            string str2 = Console.ReadLine();

            bool result=CheckAnagram(str1, str2);
            if (result == true)
            {
                Console.WriteLine("Two string are Anagram.");
            }
            else
            {
                Console.WriteLine("Two string are not Anagram.");

            }
            Console.ReadKey();
        }
        public static bool CheckAnagram(string str1, string str2)
        {
            char[] char1 = str1.ToCharArray();
            char[] char2 = str2.ToCharArray();
            Array.Sort(char1);
            Array.Sort(char2);
            for (int i = 0; i < char1.Length; i++)
            {
                if (char1[i] != char2[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
