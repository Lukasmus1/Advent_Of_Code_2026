namespace AOC26.Days;

public class DayThree : IDays
{
    private List<List<char>> GetInput()
    {
        List<List<char>> res = new();

        foreach (string line in File.ReadLines("Inputs/input3.txt"))
        {
            res.Add(line.ToCharArray().ToList());
        }

        return res;
    }
    
    public string SolvePartOne()
    {
        List<List<char>> input = GetInput();

        int res = 0;
        
        for (int y = 0; y < input.Count; y++)
        {
            for (int x = 0; x < input[y].Count; x++)
            {
                if (input[y][x] == '.')
                    continue;

                List<char> remaining = input[y][(x+1)..];
                for (int tempX = 0; tempX < remaining.Count; tempX++)
                {
                    if (remaining[tempX] == '.')
                        continue;

                    int boxSize = tempX + 1;
                    
                    if (input.Count <= y + boxSize)
                        break;
                    
                    if (input[y + boxSize][x] == '#' && input[y + boxSize][x + boxSize] == '#')
                        res++;
                }
            }
        }

        return res.ToString();
    }

    public string SolvePartTwo()
    {
        List<List<char>> input = GetInput();

        int res = 0;

        for (int y = 0; y < input.Count; y++)
        {
            for (int x = 0; x < input[y].Count; x++)
            {
                if (input[y][x] == '.')
                    continue;

                for (int tempY = 1; tempY < input.Count - y; tempY++)
                {
                    for (int tempX = 1; tempX < input[tempY].Count - x; tempX++)
                    {
                        if (input[y + tempY][x + tempX] == '.')
                            continue;

                        (int, int) coordC = (y + tempX, x - tempY);
                        
                        if (coordC.Item1 >= input.Count || coordC.Item1 + tempY >= input.Count || coordC.Item2 < 0)
                            break;

                        if (input[coordC.Item1][coordC.Item2] == '#' && input[coordC.Item1 + tempY][coordC.Item2 + tempX] == '#')
                            res++;

                    }   
                }
            }
        }

        return (int.Parse(SolvePartOne()) + res).ToString();
    }
}