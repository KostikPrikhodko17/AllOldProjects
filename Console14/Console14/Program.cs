using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Point
    {
        public Point(int x, int y)
        {
            _x = x;
            _y = y;
        }
        private int _x;
        private int _y;

        public void Print()
        {
            Console.WriteLine($"X: {_x}\tY: {_y}");
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Console.Write("Введите коринаты: ");
            int cordinateries = int.Parse(Console.ReadLine());
            int cordinateries2 = int.Parse(Console.ReadLine());

            Point point = new Point(x: cordinateries, y: cordinateries2);
            point.Print();
        }
    }
}