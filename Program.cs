using System;

namespace ConsoleAppLogicMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1) Contains digit 3
            Console.WriteLine("IfNumberContains3(7201432) → " + IfNumberContains3(7201432));
            Console.WriteLine("IfNumberContains3(87501) → " + IfNumberContains3(87501));
            Console.WriteLine();

            // 2) Divisible by 2 or 3
            Console.WriteLine("DivisibleBy2Or3(15, 30) → " + DivisibleBy2Or3(15, 30));
            Console.WriteLine("DivisibleBy2Or3(2, 90) → " + DivisibleBy2Or3(2, 90));
            Console.WriteLine("DivisibleBy2Or3(7, 12) → " + DivisibleBy2Or3(7, 12));
            Console.WriteLine();

            // 3) Reverse string in-place
            char[] s1 = { 'h', 'e', 'l', 'l', 'o' };
            ReverseString(s1);
            Console.WriteLine("Reversed: " + new string(s1));

            char[] s2 = { 'H', 'a', 'n', 'n', 'a', 'h' };
            ReverseString(s2);
            Console.WriteLine("Reversed: " + new string(s2));

            Console.ReadLine();
        }

        // 1) Check if number contains digit 3
        static bool IfNumberContains3(int number)
        {
            while (number > 0)
            {
                int digit = number % 10;

                if (digit == 3)
                    return true;

                number = number / 10;
            }

            return false;
        }

        // 2) Divisible by 2 or 3
        static int DivisibleBy2Or3(int a, int b)
        {
            bool aDiv = (a % 2 == 0 || a % 3 == 0);
            bool bDiv = (b % 2 == 0 || b % 3 == 0);

            if (aDiv && bDiv)
                return a * b;
            else
                return a + b;
        }

        // 3) Reverse char array in-place
        static void ReverseString(char[] s)
        {
            int left = 0;
            int right = s.Length - 1;

            while (left < right)
            {
                char temp = s[left];
                s[left] = s[right];
                s[right] = temp;

                left++;
                right--;
            }
        }
    }
}
