using System.Text;

namespace AOC26.Days;

public class DayTwo : IDays
{
    private string GetInput()
    {
        return File.ReadAllText("Inputs/input2.txt");
    }

    private static int Traverse(string input)
    {
        const string pattern = "roygbv";
        int res = 0;
        
        int currentIndex = 0;
        
        foreach (char wp in input)
        {
            int indexOfWp = pattern.IndexOf(wp);
            if (indexOfWp <= currentIndex)
            {
                int travelDistance = pattern.Length - currentIndex + indexOfWp;
                
                res += travelDistance;
            }
            else
            {
                res += indexOfWp - currentIndex;
            }

            currentIndex = indexOfWp;
        }
        
        return res;
    }
    
    public string SolvePartOne()
    {
        string input = GetInput();

        return Traverse(input).ToString();
    }

    public string SolvePartTwo()
    {
        string input = GetInput();

        StringBuilder sb = new();
        const string newPattern = "rvbgyo";

        foreach (char wp in newPattern)
        {
            for (int i = 0; i < input.Count(c => c == wp); i++)
            {
                sb.Append(wp);
            }
        }
        
        return Traverse(sb.ToString()).ToString();
    }
}