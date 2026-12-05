namespace AdventOfCode2026.Models.Day5;

public class OctCommand : Command
{
    public override string ApplyTo(string value)
    {
        return Convert.ToString(long.Parse(value), 8);
    }
}