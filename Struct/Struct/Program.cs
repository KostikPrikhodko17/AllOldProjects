using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    struct Point2D
    {
        public double X;
        public double Y;

        public Point2D(double X, double Y)
        {
            this.X = X;
            this.Y = Y;
        }

        public void Move(double deltaX, double deltaY)
        {
            X += deltaX;
            Y += deltaY;
        }
        public double DistanceTo(Point2D other)
        {
            return Math.Sqrt(Math.Pow(X - other.X, 2) + Math.Pow(Y - other.Y, 2));
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Point2D point1 = new Point2D(0, 0);

            Point2D point2 = new Point2D(3, 4);

            Console.WriteLine($"Точка 1: {point1}");
            Console.WriteLine($"Точка 2: {point2}");

            point1.Move(1, 1);
            Console.WriteLine($"Точка 1 после перемещения: {point1}");

            double DistanceTo = point1.DistanceTo(point2);

            Console.WriteLine($"Растояние между точками: {DistanceTo:F2}");
        }
    }
}