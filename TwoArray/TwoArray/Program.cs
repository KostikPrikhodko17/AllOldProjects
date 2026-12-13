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
            int[,] myArray = new int[3,4] 
            {
                { 12, 14, 15, 17 },
                { 21, 23, 25, 24 },
                { 26, 4, 55, 56 }
            };
            Console.WriteLine("Измерения в массиве: " + myArray.Rank + "\n"); // Количество измерений массива.
            Console.WriteLine("Вывод массива: ");
            foreach (var item in myArray)
            {
                Console.Write(item + " ");
            }

            Console.ReadKey();
            Console.Clear();

            int[,] myArray2 = new int[5,6];

            Random random = new Random();

            for (int i = 0; i < myArray2.GetLength(0); i++)
            {
                for (int j = 0; j < myArray2.GetLength(1); j++)
                {
                    myArray2[i,j] = random.Next(50, 150);
                }
            }
            for (int i = 0; i < myArray2.GetLength(0); i++)
            {
                for (int j = 0; j < myArray2.GetLength(1); j++)
                {
                    Console.Write(myArray2[i,j] + "\t"); // Инициализация массива случайными числами.
                }
                Console.WriteLine();
            }

            Console.ReadKey();
            Console.Clear();

            string[,] strArray = new string[2,3];

            for (int i = 0; i < strArray.GetLength(0); i++)
            {
                for (int j = 0; j < strArray.GetLength(1); j++)
                {
                    Console.Write("Введите что-нибудь: ");
                    strArray[i,j] = Console.ReadLine();
                }
            }
            Console.WriteLine();

            for (int i = 0; i < strArray.GetLength(0); i++)
            {
                for (int j = 0; j < strArray.GetLength(1); j++)
                {
                    Console.Write(strArray[i,j] + "\t");
                }
                Console.WriteLine();
            }
            Console.ReadKey();
            Console.Clear();
        }
    }
}