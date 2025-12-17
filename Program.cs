namespace _1217_06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 89, 34, 78, 45 };
            BubbleSort(arr);
            Console.WriteLine(string.Join(", ", arr));
        }

        static void BubbleSort(int[] data)
        {
            for (int j = 0; j < data.Length -1;j++)
            {
                if (data[j] > data[ j+1 ])
                {
                    int temp = data[j]; 
                    data[j] = data[j + 1];
                    data[j + 1] = temp;
                }
            }
        }
    }
}

