using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Find_the_largest_no_of_Array
    {
        static void Main(string[] args)
        {
            int[] arr = { 23, 34, 56, 21, 21, 34, 103 };

            int largest = arr[0];
            for(int i=0; i<arr.Length; i++)
            {
                if(arr[i] > largest)
                {
                    largest = arr[i];
                }
            }
            Console.WriteLine("The Largest Element is :"+largest);
            Console.ReadLine();
        }
    }
}
