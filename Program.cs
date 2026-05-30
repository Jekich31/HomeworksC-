using System;
using System.Linq;

class Program
{
    static void Main()
    {
        string[] countries1 = { "Ukraine", "Poland", "Germany", "Ukraine", "France" };
        string[] countries2 = { "Germany", "Italy", "Poland", "Spain" };

        Console.WriteLine("Array 1: " + string.Join(", ", countries1));
        Console.WriteLine("Array 2: " + string.Join(", ", countries2));
        Console.WriteLine();

        var difference = countries1.Except(countries2);
        Console.WriteLine("1. Difference (Arr 1 - Arr 2): " + string.Join(", ", difference));

        var intersection = countries1.Intersect(countries2);
        Console.WriteLine("2. Intersection of arrays: " + string.Join(", ", intersection));

        var union = countries1.Union(countries2);
        Console.WriteLine("3. Array's unification: " + string.Join(", ", union));

        var distinctFirst = countries1.Distinct();
        Console.WriteLine("4. First arr with no repeatings: " + string.Join(", ", distinctFirst));
    }
}