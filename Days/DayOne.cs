namespace AOC26.Days;

public class DayOne : IDays
{
    private List<string> GetInput()
    {
        return File.ReadAllLines("Inputs/input1.txt").ToList();
    }

    private Dictionary<string, int> GetAmounts()
    {
        List<string> input = GetInput();
        Dictionary<string, int> countDic = new();
        
        foreach (string item in input)
        {
            if (!countDic.TryAdd(item, 1))
            {
                countDic[item]++;
            }
        }   
        
        return countDic;
    }
    
    public string SolvePartOne()
    {
        Dictionary<string, int> countDic = GetAmounts();
        long res = 1;
        
        for (int i = 0; i < 3; i++)
        {
            KeyValuePair<string, int> pair = countDic.First(x => x.Value == countDic.Values.Max());
            res *= int.Parse(pair.Key);
            
            countDic.Remove(pair.Key);
        }
        
        return res.ToString();
    }

    public string SolvePartTwo()
    {
        Dictionary<string, int> countDic = GetAmounts();
        long res = 1;
        
        for (int i = 0; i < 3; i++)
        {
            KeyValuePair<string, int> pair = countDic.First(x => x.Value == countDic.Values.Min());
            res *= int.Parse(pair.Key);
            
            countDic.Remove(pair.Key);
        }
        
        return res.ToString();
    }
}