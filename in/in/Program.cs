using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void Foo(in int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i] + "\t");
            }
        }
        static int[] Sum(in int[] numbers)
        {
            return numbers;
        }
        static void Main(string[] argg)
        {
            int[] myArray = { 1, 3, 12, 16, 7, 5 };
            Foo(myArray);

            Console.WriteLine("\n");
            int[] myArray2 = { 1, 2, 3, 4 };

            for (int i = 0; i < myArray2.Length; i++)
            {
                int[] result = Sum(myArray2);
                Console.Write(result[i]+ "\t");
            }
        }
    }
}