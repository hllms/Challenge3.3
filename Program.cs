namespace Challenge3._3
{
    internal class Program
    {
        static void TargetLocator(int[] array, int target)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = i + 1; j < array.Length; j++)
                    if (array[i] + array[j] == target)
                    {
                        Console.WriteLine($"Output: [{i}, {j}]");
                        break;
                    }
            }
        }
        static void Main(string[] args)
        { 
            int[] array = new int[] { 11, 3, 2, 15, 7 };
            int target = 9;
            TargetLocator(array, target);
        }
    }
}
