using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Gun
    {
        public Gun(bool isLoaded)
        {
            _isLoaded = isLoaded;
            // isLoaded = true;
            // Reload();
        }
        private bool _isLoaded;

        private void Reload()
        {
            Console.WriteLine("Заряжаю...");

            _isLoaded = true;

            Console.WriteLine("Заряженно!");
        }
        public void Shoot()
        {
            if (!_isLoaded)
            {
                Console.WriteLine("Орудие не заряжено!");
                Reload();
            }
            Console.WriteLine("Бум-бум\n");
            _isLoaded = false;
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Gun gun = new Gun(isLoaded: true);
            gun.Shoot();
        }
    }
}