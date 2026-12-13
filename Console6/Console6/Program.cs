using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void ElementArray(ref int[] array, int index, int newValue)
        {
            if (index >= 0 && index < array.Length)
            {
                array[index] = newValue;
            }
        }

        static void Main(string[] argg)
        {
            int[] numbers = { 1, 2, 3 };
            Console.WriteLine($"До изменения: {string.Join(", ", numbers)}");

            Random random = new Random();
            int newNumbers = random.Next(500);
            int indexRandom = random.Next(3);
            ElementArray(ref numbers, indexRandom, newNumbers);

            Console.WriteLine($"После изменения: {string.Join(", ", numbers)}");
        }
    }
}