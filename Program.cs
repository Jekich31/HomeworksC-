using System;

namespace Project26._04
{
    public class Class1
    {
        static void Main()
        {
            Random random = new Random();
            int[,] arr = new int[5, 5];

            int min = int.MaxValue;
            int max = int.MinValue;

            int minIndex = 0;
            int maxIndex = 0;

            int index = 0;

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    int value = random.Next(-100, 100);
                    arr[i, j] = value;

                    Console.Write(value + "\t");

                    if (value < min)
                    {
                        min = value;
                        minIndex = index;
                    }

                    if (value > max)
                    {
                        max = value;
                        maxIndex = index;
                    }

                    index++;
                }
                Console.WriteLine();
            }

            int start = Math.Min(minIndex, maxIndex);
            int end = Math.Max(minIndex, maxIndex);

            int sum = 0;
            index = 0;

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (index > start && index < end)
                    {
                        sum += arr[i, j];
                    }
                    index++;
                }
            }

            Console.WriteLine("\nMin = " + min);
            Console.WriteLine("Max = " + max);
            Console.WriteLine("Sum between them = " + sum);
        }
    }
}