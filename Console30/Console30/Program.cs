using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    interface IDriveCar
    {
        void DriveingSafety();
    }

    interface IBike : IDriveCar
    {
        void Price();
    }

    class Volvo : IDriveCar
    {
        public void DriveingSafety()
        {
            Console.WriteLine($"{GetType().Name}: безопасный автомобиль.");
        }
    }

    class Lada : IDriveCar
    {
        public void DriveingSafety()
        {
            Console.WriteLine($"{GetType().Name}: Безопасный, если аккуратно ездишь.");
        }
    }

    class Buggatti : IBike
    {
        public void DriveingSafety()
        {
            Console.WriteLine($"{GetType().Name}: Если вы гонщик, тогда подходит.");
        }
        public void Price()
        {
            Console.WriteLine($"{GetType().Name}: Только очень дорого.");
        }
    }

    class Yamaha : IBike
    {
        public void DriveingSafety()
        {
            Console.WriteLine($"{GetType().Name}: Безопасности нет никакокой.");
        }
        public void Price()
        {
            Console.WriteLine($"{GetType().Name}: За то цена не большая. Всего лишь яму вырыть.");
        }
    }

    class Player
    {
        public void DriveingSafety(IDriveCar driveCar)
        {
            driveCar.DriveingSafety();
        }
        public void Price(IBike bike)
        {
            bike.Price();
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Player player = new Player();

            IDriveCar[] variants = { new Volvo(), new Lada(), new Buggatti(), new Yamaha() };
            foreach (var item in variants)
            {
                player.DriveingSafety(item);
                Console.WriteLine();
            }
            player.Price(new Buggatti());

            Console.WriteLine();
            
            player.Price(new Yamaha());
        }
    }
}