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
            Console.WriteLine("Введите число рождения: ");
            int dateBirthday = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите месяц рождеения: ");
            int month = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите год рождения: ");
            int year = int.Parse(Console.ReadLine());

            Console.WriteLine($"{dateBirthday}.{month}.{year} вы родились."); 
        }
    }
}