using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    static class MyClass
    {
        static MyClass()
        {
            quantityStudents++;
        }
        private static int quantityStudents = 22;
        public static void Print()
        {
            Console.WriteLine("Количество студентов класса: " + quantityStudents);
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            MyClass.Print();
        }
    }
}