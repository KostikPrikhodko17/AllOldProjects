using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void Foo(float yearsOld)
        {
            Console.WriteLine("Тебе " + yearsOld + " лет.\tПочти 18");
        }
        static int Bar(float value, int value2)
        {
            int result = (int)(value2 + value);
            return result;
        }
        static void Main(string[] argg)
        {
            double a = 17.9;
            Foo((float)a);

            int b = 5;
            float c = b;
            Console.WriteLine(c);

            double d = 0; // 5.5
            bool i = Convert.ToBoolean(d);
            Console.WriteLine(i);

            Console.Write("Введите два числа.");
            Console.Write("\nЦелое число: ");
            int numberBar = int.Parse(Console.ReadLine());
            Console.Write("\nЧисло с запятой: ");
            float number2Bar = float.Parse(Console.ReadLine());
            int result = Bar(numberBar, (int)number2Bar);
            Console.WriteLine(result);
        }
    }
}