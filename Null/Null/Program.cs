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
            int[] a = new int[4];

            Random random = new Random();

            for (int i = 0; i < a.Length; i++)
            {
                a[i] = random.Next(100); // это все в последствии очистит Colletions.Generic
            }
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write(a[i] + "\t");
            }
            a = null; // ссылка на heap удалена

            Console.WriteLine(a[0]); // ошибка. System.NullReferenceException
        }
    }
}