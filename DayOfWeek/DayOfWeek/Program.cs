using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        enum DayOfWeek : byte // enum == перечисления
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
            DayOfWeek dayOfWeek = DayOfWeek.Wednesday;

            Console.WriteLine(Enum.GetUnderlyingType(typeof(DayOfWeek))); // Тип данных enum

            Console.WriteLine(dayOfWeek); // вывод дня недели

            Console.WriteLine((int)dayOfWeek); // преобразование enum к int

            Console.WriteLine((DayOfWeek)3); // вывод третьего дня недели

            DayOfWeek nextDay = GetNextDay(dayOfWeek);

            Console.WriteLine(nextDay); // вывод следующего дня недели

            static DayOfWeek GetNextDay(DayOfWeek day)
            {
                if (day < DayOfWeek.Sunday)
                {
                    return day + 1;
                }
                return DayOfWeek.Mondey;
            }
        }
    }
}