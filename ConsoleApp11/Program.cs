using System;

namespace ConsoleApp11
{
    internal class Program
    {
        static readonly string[] units =
        {
            "zero","one","two","three","four","five","six","seven","eight","nine",
            "ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen",
            "seventeen","eighteen","nineteen"
        };

        static readonly string[] tens =
        {
            "","", "twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"
        };

        static void Main()
        {
            Console.Write("Enter a number: ");
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Invalid number");
                return;
            }

            Console.WriteLine("In words: " + ConvertToWords(number));
        }

        static string ConvertToWords(int number)
        {
            if (number == 0)
                return "zero";

            if (number < 0)
                return "minus " + ConvertToWords(-number);
             
            string words = string.Empty;

            if (number >= 1000)
            {
                words += units[number / 1000] + " thousand ";
                number %= 1000;
            }

            if (number >= 100)
            {
                words += units[number / 100] + " hundred";
                number %= 100;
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

            return words.Trim();
        }
    }
}
