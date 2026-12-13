using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    public enum LogLevel
    {
        Debug,
        Info,
        Warning,
        Error,
        Fatal
    }
    interface ILogger
    {
        void Log(LogLevel logLevel, string message);

        void Foo() // очень сомнительная фича. не стоит в interface  писать реализацию. Лучше написать Extensions метод.
        {
            Console.WriteLine("Foo.");
        }
    }

    public class ConsoleLogger : ILogger
    {
        public void Log(LogLevel logLevel, string message)
        {
            switch (logLevel)
            {
                case LogLevel.Debug:
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case LogLevel.Info:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case LogLevel.Warning:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case LogLevel.Error:
                case LogLevel.Fatal:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine($"{DateTime.Now}: {message}");
            Console.ResetColor();
        }
    }
    class Program
    {

        static void Main(string[] argg)
        {
            ILogger consoleLogger = new ConsoleLogger();
            consoleLogger.Log(LogLevel.Debug, "some event");
            Console.WriteLine();
            consoleLogger.Log(LogLevel.Info, "some info");
            Console.WriteLine();
            consoleLogger.Log(LogLevel.Warning, "some warning");
            Console.WriteLine();
            consoleLogger.Log(LogLevel.Fatal, "some fatal error");
            Console.WriteLine();

            consoleLogger.Foo();
        }
    }
}