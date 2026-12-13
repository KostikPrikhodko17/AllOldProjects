using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }
        static void Main(string[] argg)
        {
            int X = 10, Y = 20;
            Console.WriteLine($"До использования Swap: X: {X}\tY: {Y}");
            Swap(ref X, ref Y);
            Console.WriteLine($"\nПосле использования Swap: X: {X}\tY: {Y}");
        }
    }
}