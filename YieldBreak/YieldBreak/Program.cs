using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    internal class Program
    {
        public static IEnumerable<int> GetNumberWithTimeout(TimeSpan timeout)
        {
            var stopwatch = Stopwatch.StartNew();

            for (int i = 0; true; i++)
            {
                if (stopwatch.Elapsed >= timeout)
                {
                    Console.WriteLine("Timeout reached. Stopping iteration...");
                    yield break;
                }
                yield return i;
            }
        }
        static void Main(string[] argg)
        {
            foreach (var numbers in GetNumberWithTimeout(TimeSpan.FromSeconds(4)))
            {
                Console.WriteLine(numbers);
            }
        }
    }
}