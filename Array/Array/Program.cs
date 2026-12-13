using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void Main(string[] argg)
        {
            int[] myArray = new int[3];
            myArray[0] = 330;
            myArray[1] = 10;
            myArray[2] = 333333;

            for (int i = 0; i < myArray.Length; i++)
            {
                Console.WriteLine("\n" + myArray[i]);
            }

            string[] Name = {"Tom", "Djerry", "Scwirty", "Shalun"};

            for (int i = 0; i < Name.Length; i++)
            {
                Console.Write("\t" + Name[i]);
            }

            byte[] Numbers = new byte[3];
            Numbers[0] = 12;

            for (int i = 0; i < Numbers.Length; i++)
            {
                Console.Write("\t" + Numbers[i]);
            }
            int[] mums = { 1, 3, 5, 7, 8, 10};

            for (int i = 0; i < mums.Length; i++)
            {
                Console.WriteLine("\t" + mums[i]);
            }
        }
    }
}