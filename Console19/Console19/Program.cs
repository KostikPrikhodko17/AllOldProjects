using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Education
    {
        private static string connectId;

        static Education()
        {
            EducationSeverId educationSeverId = new EducationSeverId();
            connectId = educationSeverId.serverConnectId();
        }

        public void Print()
        {
            Console.WriteLine("Использую: " + connectId);
        }
    }
    class EducationSeverId
    {
        public string serverConnectId()
        {
            return "server r6";
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Education education = new Education();

            Console.WriteLine("В кооманду нужен разработчик... \nДать права второму разработчику? \nДа\tНет");

            string choice = Console.ReadLine();
            if (choice == "Да" || choice == "да")
            {
                Console.WriteLine("Права уже предоставлены. ");
                education.Print();
            }
            else if (choice == "Нет" || choice == "нет")
            {
                Console.WriteLine("Пока что мы попробуем справится сами.");
            }
            else
            {
                Console.WriteLine("Ошибка! Такого ответа нет.");
            }
        }
    }
}