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
            Console.WriteLine("Чтобы войти введите пароль. У вас 5 попыток.");
            for (int i = 0; i <= 5; i++)
            {
                if (i == 0)
                {
                    continue;
                }
                string password = Console.ReadLine();

                if (password == "Magnussen")
                {
                    Console.WriteLine("Пароль верный");
                    break;
                }
                else
                {
                    Console.WriteLine("Пароль неверный!\tПодсказка:Sherlok Holms");
                }

                Console.WriteLine("Попыток истрачено: " + i);
            }
        }
    }
}