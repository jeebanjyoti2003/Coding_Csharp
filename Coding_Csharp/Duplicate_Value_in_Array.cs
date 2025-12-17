using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Duplicate_Value_in_Array
    {
        static void Main(string[] args)
        {
            int[] Number = {1,3, 2, 3, 4, 5,1};
            Console.WriteLine("Duplicates No. Are:");
            for (int i = 0; i < Number.Length; i++)
            {

                for (int j = i + 1; j < Number.Length; j++)
                {

                    if (Number[i] == Number[j])
                    {
                        Console.WriteLine(Number[i]);
                    }
                }
            }
            Console.ReadLine();
        }
    }
}
