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
            string str = "1";

            byte a;

            bool result = byte.TryParse(str, out a);

            Console.WriteLine("Число: " + a);

            string str2 = "12qwerty";

            int b;

            bool result2 = int.TryParse(str2, out b);

            Console.WriteLine("Число: " + b);
        }
    }
}