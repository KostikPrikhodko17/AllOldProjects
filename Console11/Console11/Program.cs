using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        enum affairsDayOfWeek
        {
            Mondey = 1,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
        }
        static void Main(string[] argg)
        {
            affairsDayOfWeek affairsdayOfWeek = affairsDayOfWeek.Mondey;
            Console.WriteLine((int)affairsdayOfWeek);

            Console.WriteLine("Запись дел на днни недели = W.");

            string choise = Console.ReadLine();

            if (choise == "W")
            {
                for (int i = 0; i <= 100; i++)
                {
                    Console.WriteLine("\t\t" + affairsdayOfWeek);
                    Console.Write("Запишите дела: ");
                    string tasks = Console.ReadLine();

                    affairsDayOfWeek nextDay = GetNextDay(affairsdayOfWeek);
                    affairsdayOfWeek++;
                    if (nextDay == affairsDayOfWeek.Mondey)
                    {
                        break;
                    }
                }
            }
            else
            {
                Console.WriteLine("Такого варианта нет. Повторите попытку.");
            }

            static affairsDayOfWeek GetNextDay(affairsDayOfWeek day)
            {
                if (day < affairsDayOfWeek.Sunday)
                {
                    return day + 1;
                }
                return affairsDayOfWeek.Mondey;
            }
        }
    }
}