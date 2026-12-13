using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    static class Time
    {
        public static void Print(this DateTime dateTime)
        {
            Console.WriteLine(dateTime);
        }
        public static bool IsDayOfWeek(this DateTime dateTime, DayOfWeek dayOfWeek)
        {
            return dateTime.DayOfWeek == dayOfWeek;
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Console.Write("Текущая дата:\t ");

            DateTime correctDateTime = DateTime.Now;
            correctDateTime.Print();

            Console.WriteLine("\n");

            Console.Write("Введите день недели: \t");
            string choice = Console.ReadLine();
            if (choice == "Вторник" || choice == "вторник")
            {
                Console.WriteLine("Верно! Сегодня вторник. = " + correctDateTime.IsDayOfWeek(DayOfWeek.Tuesday));
            }
            else
            {
                Console.WriteLine("Не верно! " + correctDateTime.IsDayOfWeek(DayOfWeek.Monday));
            }
        }
    }
}