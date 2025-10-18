using System;
class Program
{
    static void SumSub(double a, double b, out double sum, out double sub)
    {
        sum = a + b;
        sub = a - b;
    }
    static void Main()
    {
        double x, y, s, d;
        x = Convert.ToDouble(Console.ReadLine()!);
        y = Convert.ToDouble(Console.ReadLine()!);
        SumSub(x, y, out s, out d);
        Console.WriteLine("Sum = " + s + " Sub = " + d);
    }
}
