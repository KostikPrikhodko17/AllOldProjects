using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    { // область видимости
        static int Sum(int a, int b)
        {
            return a + b;
        }
        static int Sum(int a, int b, int c)
        {
            return a + b + c;
        }
        static double Sum(double a, double b)
        {
            return a + b;
        }
        static void Main(string[] argg)
        { // область видимости
            Console.Write("Введите два числа: ");
            int value1 = Convert.ToInt32(Console.ReadLine());
            int value2 = Convert.ToInt32(Console.ReadLine());

            int result = Sum(value1, value2);
            Console.WriteLine($"{value1} + {value2} = {result}");

            Console.Write("Введитте числа: ");
            int value3, value4, value5;
            value3 = Convert.ToInt32(Console.ReadLine());
            value4 = Convert.ToInt32(Console.ReadLine());
            value5 = Convert.ToInt32(Console.ReadLine());

            int result2 = Sum(value3, value4, value5);
            Console.WriteLine($"{value3} + {value4} + {value5} = {result2}");

            Console.Write("Введите дробные числа: ");
            double value6, value7;
            value6 = Convert.ToDouble(Console.ReadLine());
            value7 = Convert.ToDouble(Console.ReadLine());

            double result3 = Sum(value6, value7);
            Console.WriteLine($"{value6} + {value7} = {result3}");
        } // область видимости
    } // область видимости
}