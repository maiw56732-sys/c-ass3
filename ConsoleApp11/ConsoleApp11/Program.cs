using System;
class Program
{
    static void Frequency(int[] arr)
    {
        bool[] visited = new bool[arr.Length];
        for (int i = 0; i < arr.Length; i++)
        {
            if (visited[i]) continue;
            int count = 1;
            for (int j = i + 1; j < arr.Length; j++)
            {
                if (arr[i] == arr[j])
                {
                    visited[j] = true;
                    count++;
                }
            }
            Console.WriteLine(arr[i] + " occurs " + count + " times");
        }
    }
    static void Main()
    {
        int n = Convert.ToInt32(Console.ReadLine());
        int[] arr = new int[n];
        for (int i = 0; i < n; i++) arr[i] = Convert.ToInt32(Console.ReadLine());
        Frequency(arr);
    }
}
