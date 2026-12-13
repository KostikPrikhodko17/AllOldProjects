using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesons
{
    class Logger
    {
        public void Info(string info)
        {
            Console.WriteLine($"|INFO| {info}");
        }
        public void Error(string info)
        {
            Console.WriteLine($"|ERROR| {info}");
        }
        public void Warn(string info)
        {
            Console.WriteLine($"|WARN| {info}");
        }
    }
    class Water
    {
        private const string CRANE_MESSAGE = "Вода идет!";
        private const string ATTEMP_WATER_MESSAGE = "Могу использовать воду!";
        private const string USE_WATER_MESSAGE = "Использую воду!";
        private const string WARN_MESSAGE = "Эй, вода уже идет!";
        private const string IS_OPEN__СRANE = "Открываю кран!";
        private const string MESSAGE_ERROR_CRAME = "Эй, сначала открой кран!";

        private readonly Logger logger;

        public Water(Logger logger)
        {
            this.logger = logger;
        }
        private bool isWaterOpen;

        public void WaterOpen()
        {
            logger.Info(IS_OPEN__СRANE);

            if(isWaterOpen)
            {
                logger.Warn(WARN_MESSAGE);
            }
            else
            {
                isWaterOpen = true;
                logger.Info(CRANE_MESSAGE);
            }
        }
        public void UseWater()
        {
            logger.Info(ATTEMP_WATER_MESSAGE);
            if (isWaterOpen)
            {
                logger.Info(USE_WATER_MESSAGE);
            }
            else
            {
                logger.Error(MESSAGE_ERROR_CRAME);
            }
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Water water = new Water(new Logger());
            water.UseWater();
            water.WaterOpen();
            water.WaterOpen();
            water.UseWater();
        }
    }
}