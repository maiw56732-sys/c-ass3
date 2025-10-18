using System;
class Program
{
    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i <= Math.Sqrt(n); i++)
            if (n % i == 0) return false;
        return true;
    }
    static void Main()
    {
        int num = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(IsPrime(num));
    }
}
