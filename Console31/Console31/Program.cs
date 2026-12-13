using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    interface IFirstInterfaceInfo
    {
        void Info();
    }

    interface ISecondInterfaceInfo
    {
        void Info();
    }

    class MyClass : IFirstInterfaceInfo, ISecondInterfaceInfo
    {
        public void Info()
        {
            Console.WriteLine("Одна реализация для двух interface.");
        }
    }

    class NewClass : IFirstInterfaceInfo, ISecondInterfaceInfo // явная реализация interface
    {
        void IFirstInterfaceInfo.Info()
        {
            Console.WriteLine("Разная реализация двух interface с помощью явной реализации.");
        }
        void ISecondInterfaceInfo.Info()
        {
            Console.WriteLine("NewClass ISecondInterface");
        }
    }
    class Program
    {
        static void FirstRealization(IFirstInterfaceInfo firstInterfaceInfo)
        {
            firstInterfaceInfo.Info();
        }

        static void SecondRealization(ISecondInterfaceInfo secondInterfaceInfo)
        {
            secondInterfaceInfo.Info();
        }
        static void Main(string[] argg)
        {
            MyClass myClass = new MyClass();
            FirstRealization(myClass);
            SecondRealization(myClass);

            Console.WriteLine();

            NewClass newClass = new NewClass();
            ((IFirstInterfaceInfo)newClass).Info();
            if (newClass is ISecondInterfaceInfo secondInterfaceInfo)
            {
                secondInterfaceInfo.Info();
            }
        }
    }
}