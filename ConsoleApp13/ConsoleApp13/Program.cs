using System;
class Program
{
    static int SecondLargest(int[] arr)
    {
        Array.Sort(arr);
        return arr[arr.Length - 2];
    }
    static void Main()
    {
        int n = Convert.ToInt32(Console.ReadLine());
        int[] arr = new int[n];
        for (int i = 0; i < n; i++) arr[i] = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(SecondLargest(arr));
    }
}
