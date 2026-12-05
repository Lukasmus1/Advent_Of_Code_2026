namespace AOC26.Days;

public class DayFive : IDays
{
    private List<string> GetInput() => File.ReadAllText("Inputs/input5.txt").Split(" ").ToList();

    private static InputType ParseInput(string input)
    {
        if (input.Contains('*')) 
            return InputType.Mult;
        
        if (input.Contains('/'))
            return InputType.Div;
        
        if (input.Contains("->"))
            return InputType.Repl;
        
        if (input.Contains("oct"))
            return InputType.Oct;
        
        if (input.Contains("bksp"))
            return InputType.Backspace;
        
        return InputType.Append;
    }

    private static string ParseAppend(string number, string line)
    {
        if (line == "0")
            return number;

        return line + number;
    }

    private static string ParseMul(string input, string line)
    {
        if (line == "0")
            return "0";
        
        int num = int.Parse(input.Replace("*", ""));

        return (int.Parse(line) * num).ToString();
    }
    
    private static string ParseDiv(string input, string line)
    {
        if (line == "0")
            return "0";
        
        int num = int.Parse(input.Replace("/", ""));

        return (int.Parse(line) / num).ToString();
    }
    
    private static string ParseRepl(string input, string line)
    {
        List<string> inputs = input.Split("->").ToList();

        return line.Replace(inputs[0], inputs[1]);
    }
    
    private int GetResultForInputs(List<string> inputs)
    {
        string line = inputs.Aggregate("0", ParseLine);

        return line.Length == 0 ? 0 : int.Parse(line);
    }

    private static string ParseLine(string line, string op)
    {
        string content = op.Replace("[", "").Replace("]", "");

        line = ParseInput(op) switch
        {
            InputType.Append => ParseAppend(content, line),
            InputType.Mult => ParseMul(content, line),
            InputType.Div => ParseDiv(content, line),
            InputType.Repl => ParseRepl(content, line),
            InputType.Backspace => line.Length == 1 ? "0" : line[.. ^1],
            InputType.Oct => Convert.ToString(int.Parse(line), 8),
            _ => line
        };

        return line;
    }
    
    public string SolvePartOne()
    {
        List<string> input = GetInput();

        HashSet<int> uniqueNumbers = new();
        
        foreach (string firstInput in input)
        {
            foreach (string secondInput in input)
            {
                foreach (string thirdInput in input)
                {
                    List<string> inputs =
                    [
                        firstInput,
                    ];
                    uniqueNumbers.Add(GetResultForInputs(inputs));
                    
                    inputs.Add(secondInput);
                    uniqueNumbers.Add(GetResultForInputs(inputs));
                    
                    inputs.Add(thirdInput);
                    uniqueNumbers.Add(GetResultForInputs(inputs));
                }
            }
        }

        return uniqueNumbers.Sum().ToString();
    }

    private void PartTwoRecursion(List<string> input, string line, HashSet<int> uniqueNumbers)
    {
        foreach (string op in input)
        {
            string nextLine = ParseLine(line, op); 

            if (nextLine.Length > 4)
                continue;
            
            if (uniqueNumbers.Add(int.Parse(nextLine)))
                PartTwoRecursion(input, nextLine, uniqueNumbers);
        }
    }
    
    public string SolvePartTwo()
    {
        List<string> input = GetInput();

        HashSet<int> uniqueNumbers = new();
        
        PartTwoRecursion(input, "0", uniqueNumbers);
        
        return uniqueNumbers.Sum().ToString();
    }
}

public enum InputType
{
    Append,
    Mult,
    Div,
    Repl,
    Oct,
    Backspace
}