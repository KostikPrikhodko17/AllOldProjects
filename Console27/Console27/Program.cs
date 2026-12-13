using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesons
{
    class Brithday
    {
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public void Print()
        {
            Console.WriteLine($"Дата рождения: {Day}.{Month}.{Year} ");
        }
    }
    class Program
    {
        static void Check(object obj)
        {
            if (obj is Brithday brithday)
            {
                brithday.Print();
            }
            else
            {
                Console.WriteLine("Некоректные данные!");
            }
        }
        static void Check2(object obj2)
        {
            Brithday brithday = obj2 as Brithday;
            if (brithday != null)
            {
                brithday.Print();
            }
            else
            {
                Console.WriteLine("Некоректные данные!");
            }
        }
        static void Main(string[] argg)
        {

            object obj = new Brithday { Day = 18, Month = 10, Year = 2007 };
            Check(obj);

            object obj2 = "";
            Check2(obj2);
        }
    }
}