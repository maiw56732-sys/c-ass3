using System;
class Program
{
    static void Main()
    {
        int r = Convert.ToInt32(Console.ReadLine());
        int c = Convert.ToInt32(Console.ReadLine());
        int[,] a = new int[r, c];
        int[,] b = new int[r, c];
        for (int i = 0; i < r; i++)
            for (int j = 0; j < c; j++)
                a[i, j] = Convert.ToInt32(Console.ReadLine());
        for (int i = 0; i < r; i++)
            for (int j = 0; j < c; j++)
                b[i, j] = a[i, j];
        for (int i = 0; i < r; i++)
        {
            for (int j = 0; j < c; j++)
                Console.Write(b[i, j] + " ");
            Console.WriteLine();
        }
    }
}
