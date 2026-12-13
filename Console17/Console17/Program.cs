using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class MyClass
    {
        public MyClass()
        {
            counter++;
        }
        private static int counter;

        public static int Counter
        {
            get { return counter; }
            private set { counter = value; }
        }
        public static int GetCounter()
        {
            return counter;
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            MyClass myClass1 = new MyClass();
            MyClass myClass2 = new MyClass();
            MyClass myClass3 = new MyClass();

            Console.WriteLine(MyClass.Counter);

            Console.WriteLine(MyClass.GetCounter());
        }
    }
}