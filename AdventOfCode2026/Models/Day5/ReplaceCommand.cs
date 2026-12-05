namespace AdventOfCode2026.Models.Day5;

public class ReplaceCommand : Command
{
    private readonly string _newValue;
    private readonly string _oldValue;

    public ReplaceCommand(string command)
    {
        var values = command.Trim('[', ']').Split("->");
        _oldValue = values[0];
        _newValue = values[1];
    }

    public override string ApplyTo(string value)
    {
        return value.Replace(_oldValue, _newValue);
    }
}