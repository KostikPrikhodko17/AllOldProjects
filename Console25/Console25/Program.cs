using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesons
{
    class Person
    {
        public string firstName { get; set; }
        public string lastName { get; set; }

        public void Print()
        {
            Console.WriteLine($"Имя: {firstName}.");
        }
    }
    class Student : Person
    {
        public int age { get; set; }

        public void Study()
        {
            Console.WriteLine($"я учусь.");
        }
    }
    class Program
    {
        static void GetFullInfo(Student student)
        {
            Console.WriteLine($"Фамилия: {student.lastName}.\nИмя: {student.firstName}.\nВозраст: {student.age}");
        }
        static void Main(string[] argg)
        {
            Person person = new Person { firstName = "Федор", lastName = "Роботов" };
            person.Print();

            Student student = new Student { firstName = "Алексей", lastName = "Рябоков", age = 21 };
            student.Print();
            student.Study();
            GetFullInfo(student);
        }
    }
}