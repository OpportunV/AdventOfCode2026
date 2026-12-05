using Common.Extensions;

namespace AdventOfCode2026.Models.Day5;

public class DivideCommand : Command
{
    private readonly long _value;

    public DivideCommand(string command)
    {
        _value = command.GetNumbers<long>()[0];
    }

    public override string ApplyTo(string value)
    {
        return (long.Parse(value) / _value).ToString();
    }
}