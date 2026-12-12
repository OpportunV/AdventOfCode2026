using Common.Models;

namespace AdventOfCode2026.Models.Day12;

public record Room
{
    public char Id { get; set; }

    public Grid<char> Recursive { get; set; }

    public Grid<char> Mundane { get; set; }

    public Room(string[] data)
    {
        Id = data[0][^3];
        Recursive = new(data[1].Split().Select(line => line.ToCharArray()).ToArray());
        Mundane = new(data[2].Split().Select(line => line.ToCharArray()).ToArray());
    }
}