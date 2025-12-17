using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Sum_of_All_Element_in_a_Array
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter The Array Size :");
            int size = int.Parse(Console.ReadLine());
            int[] Array = new int[size];
            Console.WriteLine($"Enter {size} Numbers :");
            for (int i = 0; i < size; i++)
            {
                Array[i] = int.Parse(Console.ReadLine());
            }
           int TotalSum= Sum(Array);
            Console.WriteLine("Sum Of all Element in the Array is :"+TotalSum);
            Console.ReadLine();
        }

        static int Sum(int[] arr)
        {
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            return sum;
        } 
    }
}
