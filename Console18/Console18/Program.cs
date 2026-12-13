using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class DbRepository
    {
        private static string connectionString;

        static DbRepository()
        {
            ConfigurationManager configurationManager = new ConfigurationManager();
            connectionString = configurationManager.GetConnectionString();
        }
        public void GetData()
        {
            Console.WriteLine("Использую: " + connectionString);
        }
    }
    class ConfigurationManager
    {
        public string GetConnectionString()
        {
            return "Local DB";
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            DbRepository dbRepository = new DbRepository();

            dbRepository.GetData();
        }
    }
}