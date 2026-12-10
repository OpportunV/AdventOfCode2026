using Common.Extensions;
using Common.Helpers;
using Common.Models;

namespace AdventOfCode2026.Days;

public class Day10 : Day
{
    private readonly Grid<char>[] _grids;
    private readonly Dictionary<GridPos2d, int>[] _shelterDists;
    private const char Robot = '@';
    private const char Crystal = '#';
    private const char Shelter = 'S';

    public Day10()
    {
        _grids = GetInputRaw()
            .Split("\n\n")
            .Select(section => new Grid<char>(
                section
                    .Split()
                    .Select(line => line.ToCharArray())
                    .ToArray()))
            .ToArray();

        _shelterDists = _grids.Select(_ => new Dictionary<GridPos2d, int>()).ToArray();
    }

    public override string Part1()
    {
        return _grids
            .Select((grid, i) => SolveGrid(grid, _shelterDists[i]))
            .Product()
            .ToString();
    }

    public override string Part2()
    {
        return _grids
            .Select((grid, i) => SolveBroadcast(grid, _shelterDists[i]))
            .Product()
            .ToString();
    }

    private long SolveBroadcast(Grid<char> grid, Dictionary<GridPos2d, int> shelterDist)
    {
        var starts = GetOf(grid, Robot);

        var seen = new Dictionary<GridPos2d[], long>(new PosArrayComparer())
        {
            [starts] = 0
        };
        var toVisit = new PriorityQueue<(GridPos2d[], int), int>();
        toVisit.Enqueue((starts, 0), Dist(starts, shelterDist));

        while (toVisit.TryDequeue(out var item, out var priority))
        {
            var (positions, steps) = item;
            if (priority == steps)
            {
                return steps;
            }

            if (seen.TryGetValue(positions, out var val) && val < steps)
            {
                continue;
            }

            foreach (var newDir in Directions2d.Side)
            {
                var newPositions = positions.Select(pos => Move(pos, newDir, grid)).ToArray();
                if (seen.GetValueOrDefault(newPositions, long.MaxValue) > steps + 1)
                {
                    seen[newPositions] = steps + 1;
                    toVisit.Enqueue(
                        (newPositions, steps + 1),
                        Dist(newPositions, shelterDist) + steps + 1);
                }
            }
        }

        throw new("No way to reach all the shelters.");
    }

    private int Dist(GridPos2d[] positions, Dictionary<GridPos2d, int> shelterDist)
    {
        return positions.Select(pos => shelterDist[pos]).Max();
    }

    private GridPos2d[] GetOf(Grid<char> grid, char symbol)
    {
        return grid
            .Flatten()
            .Where(item => item.Value == symbol)
            .Select(item => item.Pos)
            .ToArray();
    }

    private GridPos2d Move(GridPos2d pos, GridPos2d dir, Grid<char> grid)
    {
        var newPos = pos + dir;
        return grid[newPos] != Crystal ? newPos : pos;
    }

    private long SolveGrid(Grid<char> grid, Dictionary<GridPos2d, int> shelterDist)
    {
        return GetOf(grid, Shelter)
            .Select(shelter => FindPath(shelter, grid, shelterDist))
            .Sum();
    }

    private long FindPath(GridPos2d start, Grid<char> grid, Dictionary<GridPos2d, int> shelterDist)
    {
        shelterDist[start] = 0;
        var toVisit = new Queue<GridPos2d>();
        toVisit.Enqueue(start);

        var res = long.MaxValue;
        while (toVisit.TryDequeue(out var cur))
        {
            if (grid[cur] == Robot)
            {
                res = shelterDist[cur];
            }

            foreach (var adjacent in grid.AdjacentSide(cur))
            {
                if (adjacent.Value == Crystal)
                {
                    continue;
                }

                var next = adjacent.Pos;
                if (!shelterDist.ContainsKey(next))
                {
                    shelterDist[next] = shelterDist[cur] + 1;
                    toVisit.Enqueue(next);
                }
            }
        }

        return res;
    }

    private class PosArrayComparer : IEqualityComparer<GridPos2d[]>
    {
        public bool Equals(GridPos2d[]? x, GridPos2d[]? y)
        {
            return x.AsSpan().SequenceEqual(y.AsSpan());
        }

        public int GetHashCode(GridPos2d[] obj)
        {
            var h = new HashCode();
            foreach (var pos in obj)
            {
                h.Add(pos);
            }

            return h.ToHashCode();
        }
    }
}