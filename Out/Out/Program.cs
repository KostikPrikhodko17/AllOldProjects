using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void Bar(out int value, out int value2) // получает два числа от пользователя
        {
            value = Convert.ToInt32(Console.ReadLine());
            value2 = Convert.ToInt32(Console.ReadLine());
            // Для out обязательно нужно присваивать значение внутри метода в отличии от ref
        }
        static int Result(int num, int num2)
        {
            return num * num2;
        }
        static void Main(string[] argg)
        {
            Console.WriteLine("Ввеите два числа: \t");
            Bar(out int number, out int number2);
            Console.WriteLine($"\nВы ввели числа: {number}\t{number2}");
            int result = Result(number, number2);
            Console.WriteLine($"\n{number} * {number} = {result}");

            Console.Write("Введите что хотите: ");
            string str = Console.ReadLine();
            int.TryParse(str, out int result2);
            Console.WriteLine(result2);
        }
    }
}