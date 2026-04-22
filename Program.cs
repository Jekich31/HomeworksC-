class Hometask
{
    static void Main()
    {
        Console.Write("Enter the number: ");
        if (int.TryParse(Console.ReadLine(), out int number))
        {
            if (number < 1 || number > 100)
            {
                Console.WriteLine("Error: number out of range!");
            }
            else
            {
                if (number % 3 == 0 && number % 5 == 0)
                {
                    Console.WriteLine("Fizz Buzz");
                }
                else if (number % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (number % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(number);
                }
            }
        }
        //task2
        Console.Write("Enter number: ");
        double value = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter percentage: ");
        double percent = Convert.ToDouble(Console.ReadLine());

        double result = (value * percent) / 100;

        Console.WriteLine($"{percent}% of {value} is: {result}");
        //task3
        Console.WriteLine("Enter four numbers (after each press Enter):");

        int d1 = int.Parse(Console.ReadLine());
        int d2 = int.Parse(Console.ReadLine());
        int d3 = int.Parse(Console.ReadLine());
        int d4 = int.Parse(Console.ReadLine());
        int finalNumber = d1 * 1000 + d2 * 100 + d3 * 10 + d4;
        Console.WriteLine($"The final number is: {finalNumber}");
    }
}