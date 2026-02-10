using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int words;

            Console.WriteLine("Enter the number of words the parrot said:");
            words = int.Parse(Console.ReadLine());

            if (words > 10)
            {
                Console.WriteLine("The parrot is very intelligent");
            }
            else if (words >= 6)
            {
                Console.WriteLine("The parrot is intelligent");
            }
            else if (words >= 1)
            {
                Console.WriteLine("The parrot has average intelligence");
            }
            else
            {
                Console.WriteLine("The parrot has low intelligence");
            }

        }
    }
}
