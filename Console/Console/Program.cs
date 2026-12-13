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
            Console.WriteLine("Введите первое число: ");
            double value1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите второе число: ");
            double value2 = double.Parse(Console.ReadLine());

            double result1 = value1 + value2;
            double result2 = value1 - value2;
            double result3 = value1 * value2;
            double result4 = value1 / value2;

            Console.WriteLine($"\n{value1} + {value2} = {result1}");
            Console.WriteLine($"\n\t{value1} - {value2} = {result2}");
            Console.WriteLine($"\n\t\t{value1} * {value2} = {result3}");
            Console.WriteLine($"\n\t\t\t{value1} / {value2} = {result4}");
        }
    }
}