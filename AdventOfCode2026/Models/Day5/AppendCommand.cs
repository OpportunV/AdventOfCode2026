namespace AdventOfCode2026.Models.Day5;

public class AppendCommand : Command
{
    private readonly string _value;

    public AppendCommand(string command)
    {
        _value = command.Trim('[', ']');
    }

    public override string ApplyTo(string value)
    {
        if (value == "0")
        {
            return _value;
        }

        return $"{value}{_value}";
    }
}