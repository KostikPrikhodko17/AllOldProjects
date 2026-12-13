using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void DateOfBrith(int dateOfBrith)
        {
            Console.Write("\nУспешный ввод данных. \tЧисло вашего рождения: " + dateOfBrith);
        }
        static void Main(string[] argg)
        {
            Console.Write("Введите число рождения:  ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int dateOfBrith))
            {
                DateOfBrith(dateOfBrith);
            }
            else
            {
                Console.WriteLine("\nДанных нет. Введите их заново.");
            }
        }
    }
}