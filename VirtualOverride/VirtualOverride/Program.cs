using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesons
{
    class Car
    {
        protected int speed = 110;
        protected string marka = "Toyota";

        protected virtual void StartEngine()
        {
            Console.WriteLine("Двигатель запущен!");
        }

        public virtual void Drive()
        {
            StartEngine();
            Console.WriteLine($"Я веду {marka} со скоростью {speed} km\\ч ");
        }
    }

    class SportCar : Car
    {
        public override void Drive()
        {
            StartEngine();
            marka = "BMW";
            Console.WriteLine($"Я гоню на {marka}, со скоростью {speed + 110}");
        }
    }

    class Person
    {
        public void Drive(Car car)
        {
            car.Drive();
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Person person = new Person();

            Console.WriteLine("Вы 1 = гонщик, или просто  2 = водитель?");

            int decision = int.Parse(Console.ReadLine());

            if (decision == 2)
            {
                person.Drive(new Car());
            }
            else if (decision == 1)
            {
                person.Drive(new SportCar());
            }
        }
    }
}