using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q4
{
    public class Program
    {
        static void Main(string[] args)
        {
            int grade;

            Console.Write("Enter grade:");
            grade = int.Parse(Console.ReadLine());

            if (grade >= 90 && grade <= 100)
                Console.WriteLine('A');
            else if (grade >= 80 && grade <= 89)
                Console.WriteLine('B');
            else if (grade >= 70 && grade <= 79)
                Console.WriteLine('C');
            else if (grade >= 60 && grade <= 69)
                Console.WriteLine('D');
            else if (grade >= 55 && grade <= 59) 
                Console.WriteLine('E');
            else
                Console.WriteLine('F');
     
        }
    }
}
