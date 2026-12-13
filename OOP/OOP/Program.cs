using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Student
    {
        public Guid id; // Guid  структура для создания специальный id
        public string firstName;
        public string lastName;
        public string midleName;
        public int age;
        public string group;
    }
    class Program
    {
        static Student GetStudent()
        {
            var student = new Student();

            student.firstName = "Смит";
            student.lastName = "Смитов";
            student.midleName = "Смитович";
            student.age = 24;
            student.id = Guid.NewGuid();
            student.group = "Гарвард";

            return student;
        }
        static void Print(Student student)
        {
            Console.WriteLine("Информация о студенте: ");
            Console.WriteLine($"Id: {student.id}");
            Console.WriteLine($"Имя: {student.firstName}");
            Console.WriteLine($"Фамилия: {student.lastName}");
            Console.WriteLine($"Очество: {student.midleName}");
            Console.WriteLine($"Возраст: {student.age}");
            Console.WriteLine($"Группа: {student.group}");
        }
        static void Main(string[] argg)
        {
            var firstStudent = GetStudent();
            Print(firstStudent);
        }
    }
}