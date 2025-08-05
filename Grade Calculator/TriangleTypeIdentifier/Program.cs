using System;

namespace TriangleTypeIdentifier
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Enter side 1: ");
            if (!int.TryParse(Console.ReadLine(), out int a))
            {
                Console.WriteLine("Invalid input for side 1."); return;
            }

            Console.Write("Enter side 2: ");
            if (!int.TryParse(Console.ReadLine(), out int b))
            {
                Console.WriteLine("Invalid input for side 2."); return;
            }

            Console.Write("Enter side 3: ");
            if (!int.TryParse(Console.ReadLine(), out int c))
            {
                Console.WriteLine("Invalid input for side 3."); return;
            }

            if (a + b > c && a + c > b && b + c > a)
            {
                if (a == b && b == c)
                    Console.WriteLine("Triangle Type: Equilateral");
                else if (a == b || b == c || a == c)
                    Console.WriteLine("Triangle Type: Isosceles");
                else
                    Console.WriteLine("Triangle Type: Scalene");
            }
            else
            {
                Console.WriteLine("Invalid triangle.");
            }
        }
    }
}
