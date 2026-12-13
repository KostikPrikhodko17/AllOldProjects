using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Heart
    {
        private static int heartbeat;

        public void SetHeartBeat(int heartbeat)
        {
            Heart.heartbeat = heartbeat;
        }
        public void PrintHeartBeat()
        {
            Console.WriteLine($"Здоровое сердцебиение: {heartbeat}");
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Heart heart = new Heart();
            heart.SetHeartBeat(60);

            Heart heart2 = new Heart();
            heart.PrintHeartBeat();
        }
    }
}