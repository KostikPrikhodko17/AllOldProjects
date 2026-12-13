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
            Random random = new Random();

            int[] numbers = new int[10];

            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(100);
            }

            var result = from i in numbers where i != 17 select i;

            foreach (var item in result)
            {
                Console.Write(item + "\t");
            }
            Console.WriteLine("\n\n" + result.GetType());
        }
    }
}