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
            string str1 = "5"; // конкатенация
            string str2 = "2";
            Console.WriteLine("\nКонкатенация: " + str1 + str2);

            Console.WriteLine("\nВведите что нибудь: ");
            string str3 = Console.ReadLine();
            string str4 = Console.ReadLine();
            Console.WriteLine("\nКонкатенация: " + str3 + str4);

            Console.ReadKey();

            string str = "5";
            string str5 = "5";
            int a, b;
            a = Convert.ToInt32(str);
            b = Convert.ToInt32(str5);
            Console.WriteLine(a + b);

            string value;
            int number1, number2;

            Console.WriteLine("Введите число: ");
            value = Console.ReadLine();
            number1 = Convert.ToInt32(value);

            Console.WriteLine("Введите число: ");
            value = Console.ReadLine();
            number2 = Convert.ToInt32(value);

            int result = number1 + number2;
            Console.WriteLine(result);
        }
    }
}