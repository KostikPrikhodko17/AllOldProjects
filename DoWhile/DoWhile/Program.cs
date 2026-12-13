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
            int count = 0;
            do
            {
                count++;
                Console.WriteLine("действие");
            } while (count < 5);

            int value = 5;

            do
            {
                Console.WriteLine("\nдействие");
            } while (value < 5);

            Console.WriteLine("Введите число, сколько раз хотите повторить действие. от 1 до 5");
            int number = Convert.ToInt32(Console.ReadLine());
            do
            {
                number++;
                Console.WriteLine($"\n{number} не равно 5?");
            } while (number < 5);
        }
    }
}