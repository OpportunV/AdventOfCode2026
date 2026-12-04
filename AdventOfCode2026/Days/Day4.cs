namespace AdventOfCode2026.Days;

public class Day4 : Day
{
    private const char Unknown = '?';

    public override string Part1()
    {
        return GetInput().Sum(GetInstructions).ToString();
    }

    public override string Part2()
    {
        return GetInstructions(string.Join("", GetInput())).ToString();
    }

    private int GetInstructions(string code)
    {
        for (var step = 1; step < code.Length; step++)
        {
            if (CheckParts(code, step))
            {
                return step;
            }
        }

        return code.Length;
    }

    private bool CheckParts(string code, int step)
    {
        for (var i = 0; i < step; i++)
        {
            var chr = Unknown;
            for (var j = i; j < code.Length; j += step)
            {
                if (code[j] == Unknown)
                {
                    continue;
                }

                if (chr == Unknown)
                {
                    chr = code[j];
                }

                if (chr != code[j])
                {
                    return false;
                }
            }
        }

        return true;
    }
}