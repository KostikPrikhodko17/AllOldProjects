using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static int Sum(string message, params int[] parameters)
        {
            int result = 0;

            for (int i = 0; i < parameters.Length; i++)
            {
                result += parameters[i];
            }
            return result;
        }
        static void Foo(params object[] parameters)
        {
            string message = "Тип данных {0}, значение {1}";

            foreach (var item in parameters)
            {
                Console.WriteLine(message, item.GetType(), item);
            }
        }
        static void Main(string[] argg)
        {
            int result = Sum("Result: ",5,2,1,12,13,4,8);
            Console.WriteLine(result);
            Foo("test", 5, 'g', 5.89f, true);
        }
    }
}