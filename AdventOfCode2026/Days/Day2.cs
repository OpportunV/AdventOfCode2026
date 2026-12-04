namespace AdventOfCode2026.Days;

public class Day2 : Day
{
    private readonly string _program;
    private readonly Dictionary<char, int> _lookup;
    private const string Waypoints = "roygbv";
    private const char Start = 'r';

    public Day2()
    {
        _program = GetInputRaw();
        _lookup = Waypoints
            .Select((chr, ind) => (chr, ind))
            .ToDictionary(x => x.chr, x => x.ind);
    }

    public override string Part1()
    {
        var current = Start;
        var total = 0;

        foreach (var next in _program)
        {
            var diff = GetDiff(next, current);

            total += diff;
            current = next;
        }

        return total.ToString();
    }

    public override string Part2()
    {
        var counter = new Dictionary<char, int>();
        foreach (var command in _program)
        {
            counter.TryAdd(command, 0);
            counter[command]++;
        }

        var current = Start;
        var total = 0;

        while (counter.Count > 0)
        {
            var next = ' ';
            var maxDiff = 0;
            foreach (var candidate in counter.Keys)
            {
                var diff = GetDiff(candidate, current);
                if (diff > maxDiff)
                {
                    maxDiff = diff;
                    next = candidate;
                }
            }

            total += Waypoints.Length * counter[next];
            if (current != next)
            {
                total -= Waypoints.Length - maxDiff;
            }

            counter.Remove(next);
            current = next;
        }
        
        return total.ToString();
    }

    private int GetDiff(char next, char current)
    {
        var diff = _lookup[next] - _lookup[current];
        if (diff <= 0)
        {
            diff += Waypoints.Length;
        }

        return diff;
    }
}