using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class School
    {
        public School()
        {

        }
        public School(int MinAgeStudent)
        {
            _MinAgeStudent = MinAgeStudent;
        }

        private string proffesiaSchool = "programming";
        private int _MinAgeStudent;
        private string citiesSchool = "St Peterburg";

        public void Check()
        {
            if (_MinAgeStudent >= 18)
            {
                Console.WriteLine($"Вы приняты в школу на обучение: {proffesiaSchool} професии. В {citiesSchool} городе.");
            }
            else if (_MinAgeStudent < 18)
            {
                Console.WriteLine("Вы должны достичь совершеннолетия.");
            }
        }
        public void Print()
        {
            Console.WriteLine($"Проффесия: {proffesiaSchool}. \n Город школы: {citiesSchool}. \n Минимальный возраст: 18");
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            School school = new School();
            school.Print();

            Console.WriteLine("\n");

            Console.Write("Для обработки вашей заявки на поступление, укажите ваш возраст: ");
            int yearsOld = int.Parse(Console.ReadLine());
            School school2 = new School(MinAgeStudent: yearsOld);
            school2.Check();
        }
    }
}