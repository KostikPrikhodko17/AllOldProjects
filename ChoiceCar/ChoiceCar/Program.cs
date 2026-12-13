using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    enum Color
    {
        Red,
        Blue,
        Black,
        White
    }
    class Car
    {
        public Guid Id;
        public string nameCar;
        public int speed;
        public Color color;
        public decimal price;
    }
    class Program
    {
        static Car GetCar()
        {
            var car = new Car();

            car.nameCar = "Toyota";
            car.speed = 260;
            car.color = Color.White;
            car.price = 4000000;
            car.Id = Guid.NewGuid();

            return car;
        }
        static Car GetCar2()
        {
            Car car2 = new Car();

            car2.nameCar = "Lada";
            car2.Id = Guid.NewGuid();
            car2.speed = 180;
            car2.color = Color.Blue;
            car2.price = 1200000;

            return car2;
        }
        static void Print(Car car)
        {
            Console.WriteLine($"Марка: {car.nameCar}");
            Console.WriteLine($"Сирийный номер: {car.Id}");
            Console.WriteLine($"Скорость: {car.speed}");
            Console.WriteLine($"Цвет: {car.color}");
            Console.WriteLine($"Цена: {car.price} \n");
        }
        static void Print2(Car car2)
        {
            Console.WriteLine($"Марка: {car2.nameCar}");
            Console.WriteLine($"Сирийный номер: {car2.Id}");
            Console.WriteLine($"Скорость: {car2.speed}");
            Console.WriteLine($"Цвет: {car2.color}");
            Console.WriteLine($"Цена: {car2.price} \n");
        }
        static void Main(string[] argg)
        {
            Console.Write("В наличии есть два автомобиля: 1.Toyota \t 2.Lada\nЧто Вас интересует? 1, 2, 3 - Оба варианта.");
            int choice = int.Parse(Console.ReadLine());
            if (choice == 1)
            {
                Console.WriteLine("\n");
                var firstCar = GetCar();
                Print(firstCar);
            }
            if (choice == 2)
            {
                Console.WriteLine("\n");
                Car secondCar = GetCar2();
                Print2(secondCar);
            }
            else if (choice == 3)
            {
                Console.WriteLine("\n");
                var firstCar = GetCar();
                Print(firstCar);
                Console.WriteLine("\n");
                Car secondCar = GetCar2();
                Print2(secondCar);
            }
            else if (choice != 1 && choice != 2 && choice != 3)
            {
                Console.WriteLine("Ошибка! Повторите попытку.");
            }
        }
    }
}