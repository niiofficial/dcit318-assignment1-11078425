
using System;

namespace TicketPriceCalculator
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Enter your age: ");
            if (int.TryParse(Console.ReadLine(), out int age))
            {
                double price = (age <= 12 || age >= 65) ? 7.0 : 10.0;
                Console.WriteLine($"Ticket Price: GHC {price}");
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }
        }
    }
}
