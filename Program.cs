using Project02._05;
using System;

class Program
{
    static void DrawSquare(int size, char symbol)
    {
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                Console.Write(symbol + " ");
            }
            Console.WriteLine();
        }
    }

    static void Main()
    {
        Console.Write("Enter the size: ");
        int size = int.Parse(Console.ReadLine());

        Console.Write("Enter the symbol: ");
        char symbol = Console.ReadKey().KeyChar;
        Console.WriteLine();

        DrawSquare(size, symbol);


        Website site2 = new Website();
        site2.InputData();
        site2.OutputData();



    }
}

