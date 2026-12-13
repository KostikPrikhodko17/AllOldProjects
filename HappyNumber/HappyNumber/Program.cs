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
            Console.Write("Введите число:");
            int count = Convert.ToInt32(Console.ReadLine());
            Console.Write("Угадайте счасливое число: ");
            int ridhtNumber = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                if (ridhtNumber == 5)
                {
                    Console.WriteLine("\n\tВы выбрали счасливое число!\t");
                }
                else
                {
                    Console.WriteLine("...");
                }
            }
        }
    }
}