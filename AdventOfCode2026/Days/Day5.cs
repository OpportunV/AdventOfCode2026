using AdventOfCode2026.Models.Day5;

namespace AdventOfCode2026.Days;

public class Day5 : Day
{
    private readonly Command[] _commands;
    private readonly HashSet<string> _seen = [];

    private const int MaxLength = 4;

    public Day5()
    {
        _commands = GetInputRaw().Split(" ").Select(Command.Parse).ToArray();
    }

    public override string Part1()
    {
        Recurse("0", 3);
        return _seen.Select(int.Parse).Sum().ToString();
    }

    public override string Part2()
    {
        _seen.Clear();
        Recurse("0", -1);
        return _seen.Select(int.Parse).Sum().ToString();
    }

    private void Recurse(string current, int depth)
    {
        _seen.Add(current);
        if (depth == 0)
        {
            return;
        }

        foreach (var command in _commands)
        {
            var next = command.ApplyTo(current);
            if (depth <= -1 && (next.Length > MaxLength || _seen.Contains(next)))
            {
                continue;
            }

            Recurse(next, depth - 1);
        }
    }
}