using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Split_the_string_into_words_and_reverse_non_palindrome_words
    {
        public static void Main(string[] args)
        {
            string input = "madam table lebel money";
            string[] words = input.Split(' ');
            string result = "";

            foreach (string word in words)
            {
                if (IsPalindrome(word))
                {
                    result += word + " ";
                }
                else
                {
                    result += Reverse(word) + " ";
                }

            }
            
            Console.WriteLine(result);
            Console.WriteLine("Ok");
        }
        public static bool IsPalindrome(string word)
        {
            int i = 0,j = word.Length - 1;
            while(i<j)
            {
                if (word[i] != word[j]) return false;
                i++;j--;
            }
            return true;
        }
        public static string Reverse(string word)
        {
            char[] ch =word.ToCharArray();
            Array.Reverse(ch);
            return new string(ch);
        }
    }
}
