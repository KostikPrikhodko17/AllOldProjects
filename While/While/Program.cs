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
            Console.Write("Введите число: ");
            int value = Convert.ToInt32(Console.ReadLine());

            if (value == 0)
            {
                count = 1;
            }
            
            while (value > 0)
            {
                int digit = value % 10;
                if (digit % 2 == 0)
                {
                    count++;
                }
                value /= 10;
            }
            Console.WriteLine($"Количество четных чисел: {count} ");

            Console.ReadKey();

            short number = 0; 
            short dayofBirhday = 18;

            while (number < dayofBirhday)
            {
                number++;
                Console.WriteLine("\nПооследнее число - твой день рождения\t " + number);
            }
        }
    }
}