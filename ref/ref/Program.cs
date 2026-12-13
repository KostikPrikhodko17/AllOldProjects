using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void Foo(ref int value)
        {
            value = 17;
        }
        static void Bar(ref int[] arr)
        {
            arr[0] = -5;
            // arr = null;
        }
        static ref int Foo(int[] numbers)
        {
            return ref numbers[0];
        }
        static void Main(string[] argg)
        {
            int a = 2;
            Foo(ref a);
            Console.WriteLine(a);

            int[] myArray = { 1, 4, 6 };
            Bar(ref myArray);
            for (int i = 0; i < myArray.Length; i++)
            {
                Console.Write("\t" + myArray[i]);
            }

            Console.WriteLine();

            int[] arr = { 2, 6, 1 };
            ref int b = ref Foo(arr);
            b = -10;
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write("\t" + arr[i]);
            }
        }
    }
}