using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class _2nd_Largest_Element_in_a_Array
    {
        static void Main(string[] args)
        {
            int[] arr = { 23, 34, 75, 89, 76, 54, 35 };
            int largest = int.MinValue;
            int SecondLargest=int.MinValue;

            foreach (int num in arr)
            {
                if(num >largest)
                {
                    SecondLargest = largest;
                    largest = num;
                }
                else if(num > SecondLargest && num != largest)
                {
                    SecondLargest=num;
                }
            }
            Console.WriteLine("The Second Largest Element in the Array is :"+SecondLargest);
            Console.ReadKey();
        }
    }
}
