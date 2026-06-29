using System;
using System.Collections.Generic;
using System.Text;

namespace CSharp_Interview_Preparation.Day1_Numbers
{
    internal class PalindromeNumber
    {
        public static void Main()
        {
            Console.WriteLine("Enter a Number:");
            int Number;
            while (!int.TryParse(Console.ReadLine(), out Number))
                Console.WriteLine("Please enter a valid Number. Not use String.");
            int OrignalNumber = Number;
            int ReverseNumber = 0;

            while (Number > 0)
            {
                int Reminder = Number % 10;
                //Console.WriteLine($"Reminder: {Reminder}");
                ReverseNumber = (ReverseNumber * 10) + Reminder;
                //Console.WriteLine($"Reverse Number: {ReverseNumber}");

                Number /= 10;
                //Console.WriteLine($"New Number: {Number}");

            }
            if (OrignalNumber==ReverseNumber)
                Console.WriteLine($"This Number {OrignalNumber} is a Palindrome.");
            else
                Console.WriteLine($"This Number {OrignalNumber} is not a Palindrome.");
        }

    }
}
