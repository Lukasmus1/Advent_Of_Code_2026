using AOC26.Days;

namespace AOC26;

internal abstract class Program
{
    static void Main(string[] args)
    {
        List<IDays> days = [new DayOne(), new DayTwo(), new DayThree(), new DayFour(), new DayFive()];
        
        for (int i = 0; i < days.Count; i++)
        {
            Console.WriteLine($"DAY {i + 1}");
            Console.WriteLine($"Part 1: {days[i].SolvePartOne()}");
            Console.WriteLine($"Part 2: {days[i].SolvePartTwo()}");
            Console.WriteLine("=================================");
        }
    }
}