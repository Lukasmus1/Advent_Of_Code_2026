namespace AOC26.Days;

public class DayFour : IDays
{
    private List<string> GetInput() => File.ReadAllLines("Inputs/input4.txt").ToList();
    private string GetInputWithoutNewlines() => File.ReadAllText("Inputs/input4.txt").ReplaceLineEndings("");

    private int SolveForEachLine(string input)
    {
        int res = 0;
        
        for (int currentPatternSize = 1; currentPatternSize <= input.Length; currentPatternSize++)
        {
            List<List<char>> tables = input.Chunk(currentPatternSize).Select(chars => chars.ToList()).ToList();

            bool isRealPattern = true;
                
            for (int indexX = 0; indexX < tables[0].Count; indexX++)
            {
                char charPattern = '-';
                bool isPattern = true;
                foreach (List<char> t in tables)
                {
                    if (indexX >= t.Count)
                    {
                        break;
                    }
                        
                    if (t[indexX] == '?')
                    {
                        continue;
                    }
                        
                    if (charPattern == '-')
                    {
                        charPattern = t[indexX];
                        continue;
                    }

                    if (charPattern == t[indexX]) 
                        continue;
                        
                    isPattern = false;
                    break;
                }

                if (isPattern) 
                    continue;
                    
                isRealPattern = false;
                break;
            }

            if (!isRealPattern) 
                continue;
                
            res += currentPatternSize;
            break;
        }
        
        return res;
    }
    
    public string SolvePartOne()
    {
        List<string> input = GetInput();

        int res = input.Sum(SolveForEachLine);

        return res.ToString();
    }

    public string SolvePartTwo()
    {
        string input = GetInputWithoutNewlines();

        return SolveForEachLine(input).ToString();
    }
}