using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void Main(string[] argg)
        {
            int[] myArray = {18, 5, 7, 2, 5, 4, 2, 1, 55};

            Console.WriteLine("Индекс массива 4: " + myArray[4]); // индекс

            Console.WriteLine("Третий элемент с конца массива: " + myArray[myArray.Length - 3]); // 3 элемент с конца

            Console.WriteLine("Первый элемент с конца массива: " + myArray[^1]); // упрощенная вартант, вывести элемент с конца

            int[] myArray2 = myArray[1..4]; // 1.. || ..4 || другое угодное действие
            for (int i = 0; i < myArray2.Length; i++)
            {
                Console.WriteLine("\t" + myArray2[i]);
            }

            Index myIndex = 8;
            Console.WriteLine("Индекс: " + myArray[myIndex]);

            Console.WriteLine($"value {myIndex.Value} isFromEnd {myIndex.IsFromEnd}");
        }
    }
}