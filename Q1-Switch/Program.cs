using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q1_Switch
{
    public class Program
    {
        static void Main(string[] args)
        {
            char op;
            int num1, num2;



            Console.WriteLine("Enter two numbers:");
            num1 = int.Parse(Console.ReadLine());
            num2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter operator:");//+,-,*,/
            op = char.Parse(Console.ReadLine());

            switch (op)
            {
                case '+':
                    Console.WriteLine(num1 + num2);
                    break;
                case '-':
                    Console.WriteLine(num1 - num2);
                    break;
                case '*':
                    Console.WriteLine(num1 * num2);
                    break;
                case '/':
                    if (num2 != 0)
                        Console.WriteLine(num1 / num2);
                    else
                        Console.WriteLine("Division by 0");
                    break;
                default:
                    Console.WriteLine("Error!");
                    break;

            }
        }
    }
}
