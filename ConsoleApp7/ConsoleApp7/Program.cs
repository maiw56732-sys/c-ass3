using System;
class Program
{
    static int Factorial(int n)
    {
        int result = 1;
        for (int i = 1; i <= n; i++) result *= i;
        return result;
    }
    static void Main()
    {
        int num = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(Factorial(num));
    }
}
