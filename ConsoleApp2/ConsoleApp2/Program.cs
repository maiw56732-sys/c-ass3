using System;
class Program
{
    static void ChangeArray(ref int[] arr) { arr[0] = 99; }
    static void Main()
    {
        int[] nums = { 1, 2, 3 };
        ChangeArray(ref nums);
        Console.WriteLine(nums[0]);
    }
}
