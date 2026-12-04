namespace AdventOfCode2026.Days;

public abstract class Day
{
    private readonly string _inputPath;

    public Day()
    {
        _inputPath = Path.Combine("Input", $"{GetType().Name}.txt");
    }

    public abstract string Part1();

    public abstract string Part2();

    protected string[] GetInput()
    {
        return File.ReadAllLines(_inputPath);
    }

    protected string GetInputRaw()
    {
        return File.ReadAllText(_inputPath);
    }
}