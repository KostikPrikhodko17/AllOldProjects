//Reference types && value types && stack && heap:
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void Foo(int a, int b)
        {
            a = 5;
            b = 7;
        }
        static void Bar(int[] arr)
        {
            arr[0] = 5;
            arr[1] = 6;
        }
        static void Main(string[] argg)
        {
            int a = 1;
            int b = 2;
            Foo(a,b);
            Console.WriteLine($"Значимый тип: \n{a} \t{b}");

            int[] array = new int[2];
            array[0] = 1;
            array[1] = 2;
            Console.WriteLine("Ссылочный тип: ");
            for (int i = 0; i < array.Length; i++)
            {
                Bar(array);
                Console.Write($"{array[i]}\t");
            }
        }
    }
}