using System;
class Program
{
    static void Main()
    {
        string s = Console.ReadLine()!;
        string[] words = s.Split(' ');
        Array.Reverse(words);
        Console.WriteLine(string.Join(" ", words));
    }
}
