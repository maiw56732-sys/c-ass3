using System;
class Program
{
    static void ChangeValue(ref int x) { x = 10; }
    static void Main()
    {
        int a = 5;
        ChangeValue(ref a);
        Console.WriteLine(a);
    }
}
