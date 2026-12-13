using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        enum Color
        {
            White,
            Red,
            Green,
            Blue,
            Orange
        }
        static void Main(string[] argg)
        {
            var values = Enum.GetValues(typeof(Color));

            foreach (var item in values)
            {
                Console.Write(item + "\t");
            }

            Console.WriteLine();
            Console.Write("Введите цвет, из этих вариантов, который вам нравится: ");
            string str = Console.ReadLine();
            Color color = (Color)Enum.Parse(typeof(Color), str, ignoreCase: true); // ignoreCase - не обращает внимание на маленькие или заглавные буквы.
            Console.WriteLine(color);
            switch (color)
            {
                case Color.White:
                    Console.WriteLine("Белый цвет очень хорош.");
                    break;
                case Color.Red:
                    Console.WriteLine("Ты знал что на самом деле, красный цвет быков не дразнит? ");
                    break;
                case Color.Green:
                    Console.WriteLine("Зеленый это цвет травы, вообщем красиво.");
                    break;
                case Color.Blue:
                    Console.WriteLine("голубой цвет. красивый цвет неба.");
                    break;
                case Color.Orange:
                    Console.WriteLine("Цвет апельсина!");
                    break;
            }
        }
    }
}