using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesons
{
    abstract class CarDealership
    {
        public abstract int price { get; }
        public abstract int MaxSpeed { get; }

        public abstract void Print();

        public void InfoCar()
        {
            Console.WriteLine($"Марка машины: {GetType().Name}.\nМаксимальная скорость: {MaxSpeed} km.\nЦена: {price} RUB ");
        }
    }

    class Toyota : CarDealership
    {
        public override int price { get { return 2800000; } }
        public override int MaxSpeed { get { return 200; } }

        public override void Print()
        {
            Console.WriteLine("За дополнительной информацией обращайтесь к менеджеру.");
        }
    }

    class Mercedes : CarDealership
    {
        public override int price { get { return 3000000;} }
        public override int MaxSpeed { get { return 230; } }

        public override void Print()
        {
            Console.WriteLine("За дополнительной информацией обращайтесь к менеджеру.");
        }
    }

    class Volvo : CarDealership
    {
        public override int price { get { return 2500000; } }
        public override int MaxSpeed { get { return 190; } }

        public override void Print()
        {
            Console.WriteLine("За дополнительной инфоромацией обращайтесь к менеджеру.");
        }
    }

    class Buyer
    {
        public void Print(CarDealership carDealership)
        {
            carDealership.Print();
        }
        public void InfoThisCar(CarDealership carDealership)
        {
            carDealership.InfoCar();
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Buyer buyer = new Buyer();

            CarDealership[] cars = { new Toyota(), new Mercedes(), new Volvo() };

            foreach (var item in cars)
            {
                buyer.InfoThisCar(item);
                buyer.Print(item);
                Console.WriteLine();
            }
        }
    }
}