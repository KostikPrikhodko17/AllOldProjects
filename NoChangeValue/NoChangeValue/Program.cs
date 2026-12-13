using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void Foo(in int value, int value2)
        {
            Console.WriteLine((value + value2) * 2); // in только для чтения
        }
        static void Main(string[] argg)
        {
            int a = 22;
            int b = 12;
            Foo(a,b);
        }
    }
}