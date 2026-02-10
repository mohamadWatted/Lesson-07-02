using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q2
{
    public class Program
    {
        static void Main(string[] args)
        {
            char animal;
            int time;

            Console.Write("Enter Animal type:");
            animal=char.Parse(Console.ReadLine());

            if(animal =='D')//إذا كان غزال
            {
                Console.Write("Enter time:");
                time=int.Parse(Console.ReadLine());
                if(time<=10)
                    Console.WriteLine("Fast");
                else
                    Console.WriteLine("Slow");
            }
            else if(animal =='T')//إذا سلحفاة
            {
                Console.Write("Enter time:");
                time = int.Parse(Console.ReadLine());
                if (time <= 600)
                    Console.WriteLine("Fast");
                else
                    Console.WriteLine("Slow");
            }


        }
    }
}
