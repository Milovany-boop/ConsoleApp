using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var chast = Console.ReadLine().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var max = chast.GroupBy(x => (x[0] - '0') * (x[1] - '0')).OrderByDescending(y => y.Count()).First();
        Console.WriteLine($"{max.Count()} {string.Join(" ", max)}");
        Console.ReadKey();
    }
}