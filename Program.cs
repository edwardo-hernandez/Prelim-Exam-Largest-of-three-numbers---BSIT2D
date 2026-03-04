using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edward_Sumadsad_Hernandez
{
    internal class Program
    {
        static void Main(string[] args)
        {

                int num1, num2, num3;

                Console.Write("Enter first number: ");
                num1 = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter second number: ");
                num2 = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter third number: ");
                num3 = Convert.ToInt32(Console.ReadLine());

                int largest;
                if (num1 >= num2 && num1 >= num3)
                {
                    largest = num1;
                }
                else if (num2 >= num1 && num2 >= num3)
                {
                    largest = num2;
                }
                else
                {
                    largest = num3;
                }

                Console.WriteLine("Largest number is: " + largest);
            }
        }
    }
    
