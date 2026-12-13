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
            List<string> tasks = new List<string>();

            bool runing = true;

            while (runing)
            {
                Console.WriteLine("== Задачи ==");
                Console.WriteLine("1. Добавить задачу");
                Console.WriteLine("2. Просмотреть задачи");
                Console.WriteLine("3. Завершить программу");
                Console.WriteLine("Выберите действие: ");

                string input = Console.ReadLine();
                
                switch (input)
                {
                    case "1":
                        Console.WriteLine("Введите задачу: ");
                        string task = Console.ReadLine();
                        tasks.Add(task);
                        Console.WriteLine("Задача добавлена");
                        break;
                    case "2":
                        Console.WriteLine("Ваши задачи");
                        if (tasks.Count == 0)
                        {
                            Console.WriteLine("Список пуст");
                        }
                        else
                        {
                            for (int i = 0; i < tasks.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {tasks[i]}");
                            }
                        }
                        break;
                    case "3":
                        runing = false;
                        break;
                    default:
                        Console.WriteLine("Невнрный ввод");
                        break;
                }
            }
            Console.WriteLine("Программа завершена");
        }
    }
}