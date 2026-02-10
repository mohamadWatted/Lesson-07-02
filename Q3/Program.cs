using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q3
{
    public class Program
    {
        static void Main(string[] args)
        {
            //كوكب الزهرة v
            //كوكب المريخ M
            char ch;
            int pass;

            Console.WriteLine("Enter M or V:");
            ch = char.Parse(Console.ReadLine());

            if (ch == 'V')//اذا كان السفر لكوكب زهرة
            {
                Console.WriteLine("Enter the number of passengersس:");
                pass = int.Parse(Console.ReadLine());//عدد المسافرين
                if (pass > 10)
                    Console.WriteLine("Hello");
                else Console.WriteLine("Hi");
            }
            else if (ch == 'M')//اذا كان الى المريخ
                Console.WriteLine("Have a nice day!");

        }
    }
}
