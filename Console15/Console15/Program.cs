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
            _lastName = lastName;
            _birthday = birthday;
        }
        public Student(string lastName, string firstName, string middleName, DateTime birthday)
        {
            _firstName = firstName;
            _middleName = middleName;
            _lastName = lastName;
            _birthday = birthday;
        }
        public Student(Student student)
        {
            _firstName = student._firstName;
            _middleName = student._middleName;
            _lastName = student._lastName;
            _birthday = student._birthday;
        }
        private string _firstName;
        private string _middleName;
        private string _lastName;
        private DateTime _birthday;

        public void Print()
        {
            Console.WriteLine($"Имя: {_firstName}\nФамилия: {_lastName}\nОчество: {_middleName}\nДата рождения: {_birthday.ToString("dd.MM.yyyy")} г.\n");
        }
        public void SetFirstName(string firstName)
        {
            _firstName = firstName;
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Student student = new Student("Петров", "Николай", "Константинович", new DateTime(2007, 10, 18));

            Student student2 = new Student(student);
            student.SetFirstName("unknow");
            student.Print();

            Console.WriteLine();

            student2.Print();
        }
    }
}