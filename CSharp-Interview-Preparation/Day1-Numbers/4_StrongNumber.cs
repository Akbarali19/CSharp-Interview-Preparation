namespace CSharp_Interview_Preparation.Day1_Numbers
{
    internal class StrongNumber
    {
        public static void Main()
        {
            Console.WriteLine("Enter a Number:");
            int Number;
            while(!int.TryParse(Console.ReadLine(),out Number))
                Console.WriteLine("Please enter a valid Number. Not use String.");
            if(Number<0)
            {
                Console.WriteLine("Your Number is Negative so i Can change it to Positive Number.");
                Number = Math.Abs(Number);
            }
            int OrignalNumber = Number;
            int Sum = 0;
            
            while(Number>0)
            {
                int Reminder = Number % 10;
                Sum = Sum + Factorial(Reminder);
                Number /= 10;
            }
            if (Sum == OrignalNumber)
                Console.WriteLine("The Number is a Strong Number.");
            else
                Console.WriteLine("The Number is not a Strong Number.");
        }
        private static int Factorial(int n)
        {
            int fact = 1;
            if (n==0)
            {
                return fact;
            }
            for (int i = 1; i <= n; i++)
            {
                fact = fact * i;
            }
            return fact;
        }
    }
}

