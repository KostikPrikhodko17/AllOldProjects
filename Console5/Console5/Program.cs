using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static int[] GetArray()
        {
            int[] result = null; // { 1, 2, 3 }
            return result; 
        }
        static void Main(string[] argg)
        {
            int[] myArray = GetArray();
            Console.WriteLine($"Сумма элементов всех чисел массива: {myArray?.Sum() ?? 0}\n");

            int[] myArray2 = null;
            myArray2 ??= new int[0];
            Console.WriteLine("Количество элементов массива: " + myArray2.Length + "\n");

            string str = null; // info
            Console.WriteLine(str ?? "нет данных\n");
            string str2 = null; // info
            str2 ??= string.Empty;
            Console.WriteLine(str2.Length);
        }
    }
}