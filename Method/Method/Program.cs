using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static int Sum(int value1, int value2)
        {
            int result = value1 * value2;
            return result;
        }
        static void PrintResult(int result)
        {
            Console.WriteLine("result: " + result);
        }
        static void PrintLine()
        {
            Console.WriteLine("Это практика, но сейчас я попробую реализовать логику.");
        }
        static void Main(string[] argg)
        {
            Console.Write("Введите числа которые надо умножить: ");
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());

            int c = Sum(a,b); // 5,5. // Consoole.WriteLine(c);
            PrintResult(c);

            PrintLine();

            Console.ReadKey();
            Console.Clear();

            string CarInfo = "Информация про BMW...";
            string HouseInfo1 = "Информация про дом...";

            Console.WriteLine($"Сделай выбор: {CarInfo}\t или {HouseInfo1}  1 или 2? ");
            int choice = Convert.ToInt32(Console.ReadLine());
            if (choice == 1)
            {
                InfoCar();
            }
            else if (choice == 2)
            {
                InfoHouse();
            }
            else
            {
                Console.WriteLine("Такого варианта не существует!");
            }
        }
        static void InfoCar()
        {
            Console.WriteLine("Машины BMW появились в 1929 году. Ценевой регламент: от 1 000 000 до 10 000 000 рублей. ");
        }
        static void InfoHouse()
        {
            Console.WriteLine("Дом можно построить за разную цену. Средняя цена 4 000 000 рублей");
        }
    }
}