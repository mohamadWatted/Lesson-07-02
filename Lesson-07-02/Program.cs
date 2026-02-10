using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_07_02
{
    public class Program
    {
        static void Main(string[] args)
        {
            double x;

            x=double.Parse(Console.ReadLine()); 

            if(x<0)
            {
                x = -x;
            }
                Console.WriteLine(x);


        }
    }
}
