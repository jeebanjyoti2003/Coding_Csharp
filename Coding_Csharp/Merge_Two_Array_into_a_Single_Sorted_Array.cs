using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coding_Csharp
{
    internal class Merge_Two_Array_into_a_Single_Sorted_Array
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter The 1st Array Size :");
            int size1=int.Parse(Console.ReadLine());
            int[] Arr1= new int[size1];
            Console.WriteLine($" Enter {size1} Numbers :");
            for (int i=0; i<size1; i++)
            {
               Arr1[i]=int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Enter The 2nd Array Size :");
            int size2 = int.Parse(Console.ReadLine());
            int[] Arr2 = new int[size2];
            Console.WriteLine($" Enter {size2} Numbers :");
            for (int i = 0; i < size2; i++)
            {
                Arr2[i] = int.Parse(Console.ReadLine());
            }

            int[] mergedarray=Merged(Arr1, Arr2);
            Console.WriteLine("The new Merged Array "+String.Join(", ", mergedarray));
            Console.ReadLine();
        }

        public static int[] Merged(int[] arr1, int[] arr2)
        {
            int[] mergedarray = new int[arr1.Length+arr2.Length];

            Array.Copy(arr1,0, mergedarray, 0, arr1.Length);
            Array.Copy(arr2,0,mergedarray, arr1.Length, arr2.Length);
            Array.Sort(mergedarray);
            return mergedarray;
        }
    }
}
