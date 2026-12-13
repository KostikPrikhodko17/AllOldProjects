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
            Console.WriteLine("Инкремент и декримент: ");

            byte value = 2;
            byte value2 = 2;

            int result = value * value2;
            Console.WriteLine($"{value} * {value2} = {result}\t");

            value2++;
            int result1 = value * value2;
            Console.WriteLine($"{value} * {value2} = {result1}");

            value2++;
            int result2 = value * value2;
            Console.WriteLine($"{value} * {value2} = {result2}");
            // инкремент ⬆️ декримент ⬇️
            value2--;
            int result3 = value * value2;
            Console.WriteLine($"{value} * {value2} = {result3}");

            value2--;
            int result4 = value * value2;
            Console.WriteLine($"{value} * {value2} = {result4}");
        }
    }
}