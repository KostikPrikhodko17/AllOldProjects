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
            Console.WriteLine("if, else if, else");

            Console.Write("Калюкулятор.\n\t Введите число: ");

            double value = Convert.ToDouble(Console.ReadLine());

            Console.Write("\tВведите число: ");

            double value2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Выберите действие: + - * /: ");

            string TheAnswer = Console.ReadLine();

            if (TheAnswer == "+")
            {
                Console.WriteLine($"{value} + {value2} = {value + value2}");
            }
            if (TheAnswer == "-")
            {
                Console.WriteLine($"{value} - {value2} = {value - value2}");
            }
            else if (TheAnswer == "*")
            {
                Console.WriteLine($"{value} * {value2} = {value * value2}");
            }
            else if (TheAnswer == "/")
            {
                Console.WriteLine($"{value} / {value2} = {value / value2}");
            }
            else
            {
                Console.WriteLine("Вы ввели какую то дичь!1!");
            }
        }
    }
}