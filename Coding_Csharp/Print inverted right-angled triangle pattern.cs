using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Print_inverted_right_angled_triangle_pattern
    {
        public static void Main(string[] args)
        {
            int row = 4;

            for (int i = 0; i <= row; i++)
            {
                int var = 1;
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(var + " ");
                    var = var * (i - j) / j;
                }
                Console.WriteLine();
            }
        }
    }
}
