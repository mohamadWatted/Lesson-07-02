using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q6
{
    public class Program
    {
        static void Main(string[] args)
        {
            double a, b, c, delta;

            Console.WriteLine("Enter three number:");
            a=double.Parse(Console.ReadLine());
            b=double.Parse(Console.ReadLine());
            c=double.Parse(Console.ReadLine());

            delta = Math.Pow(b, 2) - (4 * a * c);

            if(delta >= 0)
            {
                if(delta>0)
                    Console.WriteLine("Two Solutions");
                else
                    Console.WriteLine("One Solution");
            }
           else
                Console.WriteLine("No Solution");

        }
    }
}
