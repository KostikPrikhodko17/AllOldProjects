using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    class Program
    {
        static void Main(string[] argg)
        {
            IEnumerable<int> sequnce = [1, 2, 3];

            foreach (var number in sequnce)
            {
                Console.WriteLine(number);
            }
        }
    }
}