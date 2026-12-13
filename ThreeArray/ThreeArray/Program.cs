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
            Console.WriteLine("3-мерный массив: ");
            int[,,] myArray = // Самостоятельная инициализация
            {
                { 
                    { 17, 18, 22 },
                    { 15, 11, 32 },
                    { 44, 82, 103 },
                    { 5, 9, 9 }
                },
                { 
                    { 91, 46, 79 },
                    { 12, 43, 122 },
                    { 67, 149, 122 },
                    { 3, 2, 1}
                },
                { 
                    { 1, 2, 3},
                    { 567, 14, 26 },
                    { 3, 7, 9 },
                    { 789, 12582, 0}
                }
             };

             for (int i = 0; i < myArray.GetLength(0); i++)
             {
                for (int j = 0; j < myArray.GetLength(1); j++)
                {
                    for (int k = 0; k < myArray.GetLength(2); k++)
                    {
                        Console.Write(myArray[i,j,k] + "  ");
                    }
                }
                Console.WriteLine();
             }

             Console.WriteLine();
             Console.ReadKey();
             Console.Clear();

             int[,,] myArray2 = new int[3,3,3]; // Инициализация с помощью Random()
             
             Random random = new Random();

             for (int i = 0; i < myArray2.GetLength(0); i++)
             {
                for (int j = 0; j < myArray2.GetLength(1); j++)
                {
                    for (int k = 0; k < myArray2.GetLength(2); k++)
                    {
                        myArray2[i,j,k] = random.Next(100);
                    }
                }
             }
             for (int i = 0; i < myArray2.GetLength(0); i++)
             {
                for (int j = 0; j < myArray2.GetLength(1); j++)
                {
                    for (int k = 0; k < myArray2.GetLength(2); k++)
                    {
                        Console.Write(myArray2[i,j,k] + "\t");
                    }
                }
                Console.WriteLine();
             }

             Console.WriteLine();
             Console.ReadKey();
             Console.Clear();

             string[,,] myStr = new string[3,2,2]; // Инициализация "пользователем" с консоли
 
             Console.WriteLine("Введите массив слов, или то, что хотите: ");
             for (int i = 0; i < myStr.GetLength(0); i++)
             {
                for (int j = 0; j < myStr.GetLength(1); j++)
                {
                    for (int k = 0; k < myStr.GetLength(2); k++)
                    {
                        myStr[i,j,k] = Console.ReadLine();
                    }
                }
             }
             for (int i = 0; i < myStr.GetLength(0); i++)
             {
                for (int j = 0; j < myStr.GetLength(1); j++)
                {
                    for (int k = 0; k < myStr.GetLength(2); k++)
                    {
                        Console.Write(myStr[i,j,k] + "\t");
                    }
                }
                Console.WriteLine("\n");
             }

             Console.WriteLine();
             Console.ReadKey();
             Console.Clear();
        }
    }
}