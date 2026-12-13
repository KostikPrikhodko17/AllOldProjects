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
            int? i = null;

            Console.WriteLine(i == null);

            Console.WriteLine(i.HasValue);

            Console.WriteLine(i.GetValueOrDefault());

            Console.WriteLine(i.GetValueOrDefault(3));

            Console.WriteLine(i ?? 55);

            try
            {
                Console.WriteLine(i.Value);
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Данных нет.");
            }
        }
    }
}