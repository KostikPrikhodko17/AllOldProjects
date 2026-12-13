using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void veryImpotantInfo()
        {
            Console.WriteLine("\n\"Very important information");
        }
        static void Main(string[] argg)
        {
            Console.WriteLine("Тест на знание меня. \tЕсли все ответы будут верны - получишь приз!");

            Console.Write("1 Вопрос: \tДата рождения Константина Константиновича: ");

            string dataOfBirdth = Console.ReadLine();
            if (dataOfBirdth == "18.10.2007" || dataOfBirdth == "18.10.07" || dataOfBirdth == "18 10 2007")
            {
                Console.WriteLine("\nВерно. Правильный ответ: 18.10.2007\n" +  "\tЕще 2 вопроса.");
            }
            else
            {
                Console.WriteLine("Неправильно. осталось 2 вопроса.\n");
            }
            Console.Write("\n2 Вопрос: \tЛюбимый его напиток: ");
            string likeDrink = Console.ReadLine();
            if (likeDrink == "Кофе" || likeDrink == "кофе" || likeDrink == "Coffee" || likeDrink == "coffee")
            {
                Console.WriteLine("\nВерно. Правильный ответ: Кофе. \tЕще 1 вопрос.\n");
            }
            else
            {
                Console.WriteLine("Неправильно. Еще 1 вопрос.");
            }
            Console.Write("\n3 Вопрос: Кем он хочет стать в сфере проффессии: ");
            string likeWork = Console.ReadLine();
            if (likeWork == "Програмист" || likeWork == "програмист" || likeWork == "Programming" || likeWork == "programmir")
            {
                Console.WriteLine("\nВерно. Правильный ответ: Програмист");
            }
            else
            {
                Console.WriteLine("Неправиьно.");
            }
            if (dataOfBirdth == "18.10.2007" && likeDrink == "Кофе" ||likeDrink == "кофе" || likeDrink == "Coffee"  && likeWork == "Програмист" || likeWork == "програмист" || likeWork == "Programing")
            {
                Console.WriteLine("Поздравляю! Вы ответили верно на ввсе вопросы. Вам полагается самый ценный приз в ввиде информации о нем.");
                veryImpotantInfo();
            
            }
        
        }
    }
}