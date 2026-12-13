using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    public class Student
    {
        public string Name { get; set; }
    }
    internal class Program
    {
        static void Main(string[] argg)
        {
            foreach (var student in GetStudentsByYield())
            {
                Console.WriteLine(student.Name);
            }
        }

        private static IEnumerable<Student> GetStudentsByYield()
        {
            yield return new Student { Name = "Max" };
            yield return new Student { Name = "James" };
            yield return new Student { Name = "Olivia" };
        }
    }
}