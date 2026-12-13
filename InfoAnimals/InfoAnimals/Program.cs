using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace STUDIES
{
    class Animals
    {
        public string breed;
        public string nameAnimal;
        public string eat;
        public int speed;

        public void Print() //  не совсем правильный код, так как классу Animals везде придется тащить за собой метод Print
        {
            Console.WriteLine("Информация о животном: \n");
            Console.WriteLine($"Порода: {breed}");
            Console.WriteLine($"Животное: {nameAnimal}");
            Console.WriteLine($"Употребляемая еда: {eat}");
            Console.WriteLine($"Скорость: {speed} km");
        }
        public string GetFullInfo()
        {
            return $"{breed}. {nameAnimal}. {eat}.";
        }
    }
    class Program
    {
        static Animals GetAnimals()
        {
            var animals = new Animals();

            animals.breed = "Pantera leo\t = Большие кошки";
            animals.nameAnimal = "Лев";
            animals.eat = "meat\t = мясо";
            animals.speed = 80;

            return animals;
        }
        static void Main(string[] argg)
        {
            var firstAnimals = GetAnimals();
            firstAnimals.Print();

            string fullInfo = firstAnimals.GetFullInfo();
            Console.WriteLine("\n" + fullInfo);

            Console.WriteLine("\n\n");

            var secondAnimals = new Animals();
            secondAnimals.nameAnimal = "Noname";
            secondAnimals.Print();
        }
    }
}