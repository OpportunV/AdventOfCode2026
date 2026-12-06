using Common.Extensions;
using Common.Models;

namespace AdventOfCode2026.Days;

public class Day6 : Day
{
    private readonly Dictionary<int, HashSet<int>> _connections = [];
    private readonly int[] _corners;

    private readonly Dictionary<int, GridPos2d> _knownPositions = new()
    {
        [1] = new(47, 30),
        [2] = new(29, 59),
        [3] = new(56, 35),
    };

    private const int Target = 2026;

    public Day6()
    {
        var input = GetInput();

        foreach (var line in input)
        {
            var lights = line.GetNumbers<int>().Select(Math.Abs).ToList();

            _connections.TryAdd(lights[0], []);
            foreach (var other in lights.Skip(1))
            {
                _connections[lights[0]].Add(other);
                _connections.TryAdd(other, []);
                _connections[other].Add(lights[0]);
            }
        }

        _corners = _connections.Where(kvp => kvp.Value.Count == 2).Select(kvp => kvp.Key).ToArray();
    }

    public override string Part1()
    {
        return _connections
            .Where(kvp => kvp.Value.Count == 4)
            .First(kvp => GetDistanceBetween(kvp.Key, _corners[0]) == GetDistanceBetween(kvp.Key, _corners[1]) &&
                          GetDistanceBetween(kvp.Key, _corners[1]) == GetDistanceBetween(kvp.Key, _corners[2]))
            .Key
            .ToString();
    }

    public override string Part2()
    {
        foreach (var (cur, _) in _connections.OrderBy(kvp => kvp.Key))
        {
            var dist = GetDistanceBetween(1, cur);
            var candidates = GetWithManhattanDistance(_knownPositions[1], dist);

            foreach (var (key, pos) in _knownPositions)
            {
                dist = GetDistanceBetween(key, cur);
                candidates.IntersectWith(GetWithManhattanDistance(pos, dist));
                if (candidates.Count == 1)
                {
                    _knownPositions[cur] = candidates.First();
                    break;
                }
            }
        }

        var res = _knownPositions[Target];
        return $"{res.Row},{res.Col}";
    }

    private HashSet<GridPos2d> GetWithManhattanDistance(GridPos2d pos, int dist)
    {
        var res = new HashSet<GridPos2d>();

        for (var d = 0; d < dist; d++)
        {
            res.Add(pos + new GridPos2d(d, d - dist));
            res.Add(pos + new GridPos2d(dist - d, d));
            res.Add(pos + new GridPos2d(-d, dist - d));
            res.Add(pos + new GridPos2d(d - dist, -d));
        }

        return res;
    }

    private int GetDistanceBetween(int a, int b)
    {
        var toVisit = new Queue<(int, int)>();
        toVisit.Enqueue((a, 0));
        var seen = new HashSet<int>();

        while (toVisit.TryDequeue(out var item))
        {
            var (cur, dist) = item;
            if (cur == b)
            {
                return dist;
            }

            foreach (var next in _connections[cur])
            {
                if (seen.Add(next))
                {
                    toVisit.Enqueue((next, dist + 1));
                }
            }
        }

        throw new("There's no such connection.");
    }
}