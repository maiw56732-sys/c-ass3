using System;
class Program
{
    static string ChangeChar(string s, int pos, char c)
    {
        char[] chars = s.ToCharArray();
        chars[pos] = c;
        return new string(chars);
    }
    static void Main()
    {
        string str = Console.ReadLine()!;
        int p = Convert.ToInt32(Console.ReadLine()!);
        char ch = Convert.ToChar(Console.ReadLine()!);
        Console.WriteLine(ChangeChar(str, p, ch));
    }
}
