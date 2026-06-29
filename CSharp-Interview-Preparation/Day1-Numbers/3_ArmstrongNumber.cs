using System;
using System.Collections.Generic;
using System.Text;

namespace CSharp_Interview_Preparation.Day1_Numbers
{
    internal class ArmstrongNumber
    {
        public static void Main()
        {
            Console.WriteLine("Enter a Number:");
            int Number;
            while (!int.TryParse(Console.ReadLine(), out Number))
                Console.WriteLine("Please enter a valid Number. Not use String.");
            if (Number < 0)
            {
                Console.WriteLine("Your Number is Negative so i Can change it to Positive Number.");
                Number = Math.Abs(Number);

            }
            int orignalNumber = Number;
            int Sum = 0;
            int Digit = Number.ToString().Length;
            while (Number > 0)
            {
                int Reminder = Number % 10;
                Sum = Sum + (int)Math.Pow(Reminder, Digit);
                Number /= 10;


            }
            if (Sum == orignalNumber)
                Console.WriteLine("The Number is an Armstrong Number.");
            else
                Console.WriteLine("The Number is not an Armstrong Number.");
        }
    }
}

