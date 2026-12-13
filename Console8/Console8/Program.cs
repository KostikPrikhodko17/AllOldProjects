using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static int Sum(int a, int b, bool enabeLoging = false)
        {
            int result = a * b;

            if (enabeLoging)
            {
                Console.WriteLine("Значение переменной a = " + a);
                Console.WriteLine("Значение переменной b = " + b);
                Console.WriteLine("Результат умножения = " + result);
            }
            return result;
        }
        static void Main(string[] argg)
        {
            Console.Write("Введите числа: ");
            int firstValue = int.Parse(Console.ReadLine());
            Console.Write("\t");
            int seconfValue = int.Parse(Console.ReadLine());
            int result = Sum(a: firstValue, b: seconfValue, enabeLoging: true);
        }
    }
}