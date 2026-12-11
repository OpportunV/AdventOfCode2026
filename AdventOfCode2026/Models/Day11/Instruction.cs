using Common.Models;

namespace AdventOfCode2026.Models.Day11;

public class Instruction
{
    private readonly Func<long, bool>? _cond;
    private readonly bool? _condGreater;
    private readonly long _condValue;
    private readonly Func<long, long> _eval;
    private readonly Func<long, long> _inverse;

    public Instruction(string line)
    {
        var split = line.Split();

        _eval = acc =>
            split[3] == "-"
                ? long.Parse(split[2]) - acc
                : acc + long.Parse(split[4]);

        if (line.Contains("if"))
        {
            _condGreater = split[^2] == ">";
            _condValue = long.Parse(split[^1]);
            _cond = acc => _condGreater == true ? acc > _condValue : acc < _condValue;
        }
        else
        {
            _cond = null;
        }

        _inverse = acc =>
            split[3] == "-"
                ? long.Parse(split[2]) - acc
                : acc - long.Parse(split[4]);
    }

    public long Eval(long acc)
    {
        if (_cond == null || _cond(acc))
        {
            return _eval(acc);
        }

        return acc;
    }

    public IEnumerable<Range<long>> Inverse(Range<long> range)
    {
        var inv1 = _inverse(range.Start);
        var inv2 = _inverse(range.End - 1);
        var invStart = Math.Min(inv1, inv2);
        var invEnd = Math.Max(inv1, inv2) + 1;
        if (_condGreater == true)
        {
            invStart = Math.Max(invStart, _condValue + 1);
        }

        if (_condGreater == false)
        {
            invEnd = Math.Min(invEnd, _condValue);
        }

        if (invStart < invEnd)
        {
            yield return new(invStart, invEnd);
        }

        if (_cond == null)
        {
            yield break;
        }

        var start = range.Start;
        var end = range.End;
        if (_condGreater == true)
        {
            end = Math.Min(end, _condValue + 1);
        }

        if (_condGreater == false)
        {
            start = Math.Max(start, _condValue);
        }

        if (start < end)
        {
            yield return new(start, end);
        }
    }
}