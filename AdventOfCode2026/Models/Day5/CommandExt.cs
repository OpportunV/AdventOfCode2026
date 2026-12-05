namespace AdventOfCode2026.Models.Day5;

public static class CommandExt
{
    extension(Command)
    {
        public static Command Parse(string command)
        {
            if (command.Contains("bksp"))
            {
                return new BackspaceCommand();
            }

            if (command.Contains("oct"))
            {
                return new OctCommand();
            }

            if (command.Contains("->"))
            {
                return new ReplaceCommand(command);
            }

            if (command.Contains("[/"))
            {
                return new DivideCommand(command);
            }

            if (command.Contains("[*"))
            {
                return new MultiplyCommand(command);
            }

            return new AppendCommand(command);
        }
    }
}