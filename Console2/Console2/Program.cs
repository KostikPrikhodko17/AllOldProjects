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
            Console.Write("Введите высоту прямоуголльника: ");
            int countUp = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите ширину прямоугольника: ");
            int countDown = Convert.ToInt32(Console.ReadLine());


            for (int i = 0; i <= countUp; i++)
            {
                Console.Write("#");
                for (int j = 0; j <= countDown; j++)
                {
                    Console.Write("#");
                }
                Console.WriteLine();
            }
        }
    }
}