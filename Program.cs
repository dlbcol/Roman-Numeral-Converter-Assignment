using System;
using Humanizer;

class Program
{
    static void Main()
    {
        Console.WriteLine("Welcome to the Roman Numeral Converter!");
        Console.WriteLine("This program converts numbers to Roman numerals.");
        Console.WriteLine("Please enter a number between 1 and 3999:");

        string userInput = Console.ReadLine();

        if (int.TryParse(userInput, out int number))
        {
            if (number >= 1 && number <= 3999)
            {
                string roman = number.ToRoman();
                Console.WriteLine($"{number} in Roman numerals is {roman}");
            }
            else
            {
                Console.WriteLine("Error: Please enter a number between 1 and 3999.");
            }
        }
        else
        {
            Console.WriteLine("Error: That is not a valid number.");
        }
    }
}
