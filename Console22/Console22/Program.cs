using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    partial class World
    {
        public string nameWorld { get; set; }
        public string nameCountry { get; set; }

        public World(string nameWorld, string nameCountry)
        {
            this.nameWorld = nameWorld;
            this.nameCountry = nameCountry;
        }
        public partial string GetFullInfo();
    }
    class Program
    {
        static void Main(string[] argg)
        {
            World world = new World("Земля", "Россия");
            world.GetFullInfo();
            world.Print();
        }
    }
    
    partial class World
    {
        public partial string GetFullInfo()
        {
            return nameWorld + " " + nameCountry;
        }

        public void Print()
        {
            Console.WriteLine(GetFullInfo());
        }
    }
}