using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    class Program
    {
        static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        static void Main(string[] argg)
        {
            int value = 12;
            int value2 = 10;

            Console.WriteLine($"value: {value}\tvalue2: {value2}");
            Swap(ref value, ref value2);
            Console.WriteLine($"value: {value}\tvalue2: {value2}");

            Console.WriteLine();

            float number = 1;
            float number2 = 5;

            Console.WriteLine($"number: {number}\tnumber2: {number2}");
            Swap(ref number, ref number2);
            Console.WriteLine($"number: {number}\tnumber2: {number2}");
        }
    }
}