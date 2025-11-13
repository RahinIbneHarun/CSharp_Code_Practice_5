using System;

class Program
{
    static void Main()
    {
        int n = 1234;
        int rev = 0;
        while (n > 0)
        {
            int digit = n % 10;
            rev = rev * 10 + digit;
            n = n / 10;
        }
        Console.WriteLine("Reversed number: " + rev);
    }
}