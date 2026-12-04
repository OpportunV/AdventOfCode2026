using Common.Extensions;

namespace AdventOfCode2026.Days;

public class Day1 : Day
{
    private readonly Dictionary<long, int> _counter;
    private const int Amount = 3;

    public Day1()
    {
        var input = GetInputRaw().GetNumbers<long>();
        _counter = new();
        foreach (var number in input)
        {
            _counter.TryAdd(number, 0);
            _counter[number]++;
        }
    }

    public override string Part1()
    {
        return _counter
            .OrderByDescending(i => i.Value)
            .Take(Amount)
            .Select(pair => pair.Key)
            .Product()
            .ToString();
    }

    public override string Part2()
    {
        return _counter
            .OrderBy(i => i.Value)
            .Take(Amount)
            .Select(pair => pair.Key)
            .Product()
            .ToString();
    }
}