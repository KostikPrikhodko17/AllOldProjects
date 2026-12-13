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
            Console.WriteLine("график на неделю.");

            string DayOfWeek = Console.ReadLine();

            switch (DayOfWeek)
            {
                case "понедельник":
                    Console.WriteLine("Все обычные дела.");
                    break;
                case "вторник":
                    Console.WriteLine("Делай то же, что и вчера.");
                    break;
                case "среда":
                    Console.WriteLine("Не забудь записать видео.");
                    break;
                case "четверг":
                    Console.WriteLine("У тебя сегодня уроки БШКО.");
                    break;
                case "пятница":
                    Console.WriteLine("Сегодня собрание.");
                    break;
                case "суббота":
                    Console.WriteLine("Выходные так уж и быть - отдохни.");
                    break;
                default:
                    Console.WriteLine("яя же сказал! В выходные отдыхай.");
                    break;
            }
        }
    }
}