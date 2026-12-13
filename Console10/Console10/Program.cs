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
            Console.Write("Введите два числа: ");
            byte number = byte.Parse(Console.ReadLine());
            byte number2 = byte.Parse(Console.ReadLine());
            try
            {
                checked // проверка переполнения
                {
                    byte result = (byte)(number * number2);
                    Console.WriteLine("Результат вычисления: " + result);
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка умножения.\tОшибка переполнения");
            }

            byte c = byte.MaxValue;
            c = unchecked((byte)(c + 2));
            Console.WriteLine(c);

            byte d = byte.MinValue;
            unchecked // отключает проверку переполнения
            {
                d = (byte)(d - 1);
            }
            Console.WriteLine(d);

            double value = 1.0 / 0.0;
            Console.WriteLine(double.IsInfinity(value));
            double value2 = 0.0 / 0.0;
            Console.WriteLine(double.IsNaN(value2));
            double value3 = double.MaxValue + double.MaxValue;
            Console.WriteLine(double.IsInfinity(value3));
        }
    }
}