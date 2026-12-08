using Common.Models;

namespace AdventOfCode2026.Days;

public class Day8 : Day
{
    private readonly string _seed;
    private readonly int _start;
    private readonly int _length;
    private readonly int _seedLength;
    private const long Part2Addition = 100000000000000;

    public Day8()
    {
        var data = GetInput()
            .Select(line => line.Split()[^1])
            .ToArray();

        _seed = data[0];
        _seedLength = _seed.Length;
        _start = int.Parse(data[1]) - 1;
        _length = int.Parse(data[2]);
    }
    public override string Part1()
    {
        return string.Join("", new Range<long>(_start, _start + _length).Enumerate().Select(GetCharAt));
    }

    public override string Part2()
    {
        var start = _start + Part2Addition;
        return string.Join("", new Range<long>(start, start + _length).Enumerate().Select(GetCharAt));
    }

    private char GetCharAt(long pos)
    {
        while (pos >= _seedLength)
        {
            var delta = pos - _seedLength;
            var step = (long)Math.Sqrt(_seedLength * delta) / 2;
            while (SumOf(step) > delta)
            {
                step--;
            }

            while (SumOf(step + 1) <= delta)
            {
                step++;
            }

            pos = 2 * step - delta + SumOf(step);
        }

        return _seed[(int)pos];
    }

    private static long SumOf(long n)
    {
        return n * (n + 1) / 2;
    }
}