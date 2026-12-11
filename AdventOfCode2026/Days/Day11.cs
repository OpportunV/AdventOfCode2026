using AdventOfCode2026.Models.Day11;
using Common.Models;

namespace AdventOfCode2026.Days;

public class Day11 : Day
{
    private readonly Instruction[] _input;
    private const long Target = 2026;

    public Day11()
    {
        _input = GetInput()
            .Select(line => new Instruction(line))
            .ToArray();
    }

    public override string Part1()
    {
        return _input.Aggregate(Target, (current, ins) => ins.Eval(current)).ToString();
    }

    public override string Part2()
    {
        var curs = new List<Range<long>> { new(Target, Target + 1) };
        foreach (var ins in _input.Reverse())
        {
            var inv = curs
                .SelectMany(cur => ins.Inverse(cur))
                .Where(range => range.Ascending)
                .OrderBy(range => range.Start);

            var newRanges = new List<Range<long>>(curs.Count);
            foreach (var range in inv)
            {
                if (newRanges.Count == 0)
                {
                    newRanges.Add(range);
                    continue;
                }

                var last = newRanges[^1];
                if (last.IntersectsOrTouches(range))
                {
                    newRanges[^1] = last.Union(range);
                }
                else
                {
                    newRanges.Add(range);
                }
            }

            curs = newRanges;
        }

        return curs.Sum(range => range.Length).ToString();
    }
}