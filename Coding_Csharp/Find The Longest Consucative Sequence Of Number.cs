using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Find_The_Longest_Consucative_Sequence_Of_Number
    {
        public static void Main(string[] args)
        {
            int[] input = { 6, 100, 4, 8, 200, 1, 3, 10, 2, 7, 9 };

            var set = new HashSet<int>(input);

            int Maxlength = 0;

            List<int> LongSequence = new List<int>();

            foreach (int num in set)
            {
                if (!set.Contains(num - 1))
                {
                    int current = num;
                    List<int> temp = new List<int>();

                    while (set.Contains(current))
                    {
                        temp.Add(current);
                        current++;
                    }

                    if (temp.Count > Maxlength)
                    {
                        Maxlength = temp.Count;
                        LongSequence = temp;
                    }
                }
            }
            Console.WriteLine("[" + string.Join(",", LongSequence) + "]");
        }
    }
}
