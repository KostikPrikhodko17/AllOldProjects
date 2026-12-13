using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesons
{
    class MyLogger
    {
        public void Info(string message)
        {
            Console.WriteLine($"{DateTime.Now}\t|INFO|\t{message}");
        }
        public void Error(string message)
        {
            Console.WriteLine($"{DateTime.Now}\t|ERROR|\t{message}");
        }
        public void Warn(string message)
        {
            Console.WriteLine($"{DateTime.Now}\t|WARN|\t{message}");
        }
    }
    class Car
    {
        private const string ENGINE_IS_STARTED_MESSAGE = "Двигатель запущен!";
        private const string ATTEMP_TO_START_ENGINE_MESSAGE = "Завожу двигатель!";
          private const string ENGINE_HAS_ALREADY_STARTED_MESSAGE = "Лапоть двигатель уже запущен!";
        private const string ATTEMP_TO_DRIVE_MESSAGE = "Тапку в пол!";
        private const string DRIVE_MESSAGE = "Поехали!";
        private const string DRIVE_ERROR_MESSAGE = "Лапоть, сначала заведи двигатель!";

        private readonly MyLogger myLogger;

        public Car(MyLogger myLogger)
        {
            this.myLogger = myLogger;
        }

        private bool isEngineStarted;

        public void StartEbgine()
        {
            myLogger.Info(ATTEMP_TO_START_ENGINE_MESSAGE);

            if (isEngineStarted)
            {
                myLogger.Warn(ENGINE_HAS_ALREADY_STARTED_MESSAGE);
            }
            else
            {
                isEngineStarted = true;
                myLogger.Info(ENGINE_IS_STARTED_MESSAGE);
            }
        }
        public void Drive()
        {
            myLogger.Info(ATTEMP_TO_DRIVE_MESSAGE);
            if (isEngineStarted)
            {
                myLogger.Info(DRIVE_MESSAGE);
            }
            else
            {
                myLogger.Error(DRIVE_ERROR_MESSAGE);
            }
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Car car = new Car(new MyLogger());
            car.Drive();
            car.StartEbgine();
            car.StartEbgine();
            car.Drive();
        }
    }
}