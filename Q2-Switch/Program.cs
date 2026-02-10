using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q2_Switch
{
    public class Program
    {
        static void Main(string[] args)
        {
            int grade;
            Console.Write("Enter grade:");
            grade=int.Parse(Console.ReadLine());

            switch(grade)
            {
                case 100:
                    Console.WriteLine('A');
                    break;
                case 90:
                    Console.WriteLine('B');
                    break;
                case 80:
                    Console.WriteLine('C');
                    break;
                case 70:
                    Console.WriteLine('D');
                    break;
                case 60:
                    Console.WriteLine('E');
                    break;
                case 50:
                case 40:
                case 30:
                case 20:
                case 10:
                case 0:
                    Console.WriteLine('F');
                    break;
                default:
                    Console.WriteLine("error!");
                    break;
            }
        }
    }
}
