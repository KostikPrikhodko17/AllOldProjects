using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Reflection;

namespace STUDIES
{
    class Point
    {
        int z; // по умолчанию private
        public int x = 1;
        private int y = 44;

        private void PrintX() // бесмысленный модификатор у этого метода
        {
            Console.WriteLine($"X: {x}");
        }
        public void PrintY()
        {
            Console.WriteLine($"Y: {y}");
        }
        public void PrintPoint()
        {
            PrintX();
            PrintY();
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Point point = new Point();
            point.PrintPoint();
            var typeInfo = typeof(Point).
                GetFields(BindingFlags.Instance |
                          BindingFlags.NonPublic |
                          BindingFlags.Public);

            Console.WriteLine("\n");

            foreach (var item in typeInfo)
            {
                Console.WriteLine($"{item.Name}\tIsPrivate: {item.IsPrivate}\tIsPublic: {item.IsPublic}");
            }
        }
    }
}