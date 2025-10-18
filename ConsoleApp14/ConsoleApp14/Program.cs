using System;
class Program
{
    static int LongestDistance(int[] arr)
    {
        int maxDist = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = i + 1; j < arr.Length; j++)
            {
                if (arr[i] == arr[j])
                {
                    int dist = j - i - 1;
                    if (dist > maxDist) maxDist = dist;
                }
            }
        }
        return maxDist;
    }
    static void Main()
    {
        int n = Convert.ToInt32(Console.ReadLine());
        int[] arr = new int[n];
        for (int i = 0; i < n; i++) arr[i] = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(LongestDistance(arr));
    }
}
