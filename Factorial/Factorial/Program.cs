using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void Factorial(int count)
        {
            Console.Write("Введите число: ");
            int numberFactorial = int.Parse(Console.ReadLine());
            int factorial = 1;
            for (int i = 1; i <= numberFactorial; i++)
            {
                factorial *= i;
            }
            Console.WriteLine($"фАКТОРИАЛ: значение: {numberFactorial}. \tРезультат: {factorial}");

            if (count >= 5)
            {
                return;
            }
            count++;
            Factorial(count); // рекурсия - это вызов метода, самим методом. Она ограничена стеком - памятью.
        }
        static void Main(string[] argg)
        {
            Factorial(0);
        }
    }
}