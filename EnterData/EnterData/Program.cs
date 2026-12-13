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
            Console.WriteLine("Ввод данных в консоль: \t\tОжидание нажатие любой клавиши...");
            Console.ReadKey();

            Console.WriteLine("\nВведите что нибудь: ");
            string str = Console.ReadLine();
            Console.WriteLine("Вы ввели: " + str);

            Console.WriteLine("\nТеперь можете ввести число: ");
            string str2 = Console.ReadLine();
            Console.WriteLine("Вы велли: " + str2);
        }
    }
}