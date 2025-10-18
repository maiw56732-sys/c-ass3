using System;
class Program
{
    static int[] Merge(int[] a, int[] b)
    {
        int[] merged = new int[a.Length + b.Length];
        for (int i = 0; i < a.Length; i++) merged[i] = a[i];
        for (int i = 0; i < b.Length; i++) merged[a.Length + i] = b[i];
        Array.Sort(merged);
        return merged;
    }
    static void Main()
    {
        int n = Convert.ToInt32(Console.ReadLine());
        int[] arr1 = new int[n];
        int[] arr2 = new int[n];
        for (int i = 0; i < n; i++) arr1[i] = Convert.ToInt32(Console.ReadLine());
        for (int i = 0; i < n; i++) arr2[i] = Convert.ToInt32(Console.ReadLine());
        int[] res = Merge(arr1, arr2);
        foreach (int x in res) Console.Write(x + " ");
    }
}
