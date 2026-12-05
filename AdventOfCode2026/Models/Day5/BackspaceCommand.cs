namespace AdventOfCode2026.Models.Day5;

public class BackspaceCommand : Command
{
    public override string ApplyTo(string value)
    {
        if (value.Length > 1)
        {
            return value[..^1];
        }

        return "0";
    }
}