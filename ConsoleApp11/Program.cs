using System;
using System.Reflection.Metadata;

namespace ConsoleApp11
{
    internal class Program
    {
        // Array of words for numbers from 0 to 19
        static readonly string[] units =
        {
            "zero","one","two","three","four","five","six","seven","eight","nine",
            "ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen",
            "seventeen","eighteen","nineteen"
        };
        // Array of words for multiples of tens
        static readonly string[] tens =
        {
            "","", "twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"
        };

        // Entry point for running the program logic
        static void Run()
        {
            Console.Write("Enter a number: ");
            // TryParse safely converts user input to an integer
            // If conversion fails, display an error message

            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Invalid number");
                return;
            }
            // Convert the number to words and display the result
            Console.WriteLine("In words: " + ConvertToWords(number));
        }
        // Method to convert an integer into words 
        static string ConvertToWords(int number)
        {
            //Handle negative numbers
            if (number == 0)
                return "zero";

            if (number < 0)
                return "minus " + ConvertToWords(-number);
             
            string words = string.Empty;
            //Handle thousands
            if (number >= 1000)
            {
                words += units[number / 1000] + " thousand ";
                number %= 1000;
            }

            if (number >= 100)
            {
                words += units[number / 100] + " hundred";
                number %= 100;
                // Add a space if there are more digits to process
                if (number > 0)
                    words += " ";
                else
                    words += " ";
            }

            if (number >= 20)
            {
                words += tens[number / 10];
                number %= 10;

                if (number > 0)
                    words += " " + units[number];
            }
            else if (number > 0)
            {
                words += units[number];
            }
            // This makes sure the final output looks neat
            return words.Trim();
        }
    }
}
