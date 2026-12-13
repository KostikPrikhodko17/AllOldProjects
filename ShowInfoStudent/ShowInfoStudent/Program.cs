using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Student
    {
        public Student(string lastName, DateTime birthday)
        {
            this.lastName = lastName;
            this.birthday = birthday;
        }
        public Student(string lastName, string firstName, string middleName,  DateTime birthday) : this(lastName, birthday)
        {
            this.firstName = firstName;
            this.middleName = middleName;
        }
        private string firstName;
        private string lastName;
        private string middleName;
        private DateTime birthday;

        public void SetLastName(string lastName)
        {
            this.lastName = lastName;
        }

        public void Print()
        {
            Console.WriteLine($"Имя: {firstName}.\nФамилия: {lastName}.\nОчество: {middleName}.\nДата рождения: {birthday.ToString("dd.MM.yyyy")} г.");
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Student student = new Student("Петров", "Анатолий", "Александрович", new DateTime(2000, 10, 12));
            student.Print();
        }
    }
}