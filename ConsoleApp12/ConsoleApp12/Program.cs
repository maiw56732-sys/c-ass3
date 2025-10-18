using System;
class Program
{
    static void MaxMin(int[] arr, out int max, out int min)
    {
        max = arr[0];
        min = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > max) max = arr[i];
            if (arr[i] < min) min = arr[i];
        }
    }
    static void Main()
    {
        int n = Convert.ToInt32(Console.ReadLine());
        int[] arr = new int[n];
        for (int i = 0; i < n; i++) arr[i] = Convert.ToInt32(Console.ReadLine());
        int max, min;
        MaxMin(arr, out max, out min);
        Console.WriteLine(max + " " + min);
    }
}
