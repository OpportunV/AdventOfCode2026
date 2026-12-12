using AdventOfCode2026.Models.Day12;
using Common.Helpers;
using Common.Models;

namespace AdventOfCode2026.Days;

public class Day12 : Day
{
    private readonly Dictionary<char, Room> _rooms;
    private readonly Dictionary<(Room, GridPos2d, GridPos2d, GridPos2d, GridPos2d, int), long> _cache = new();

    private const int RecursiveAmount = 8;
    private const char T = 'T';
    private const char Blocked = '#';

    public Day12()
    {
        _rooms = GetInputRaw()
            .Split("\n\n")
            .Select(item => item.Trim())
            .Chunk(3)
            .Select(chunk => new Room(chunk))
            .ToDictionary(schematic => schematic.Id, schematic => schematic);
    }

    public override string Part1()
    {
        var room = _rooms[T];
        return Recurse(
                room,
                SidePos(GridPos2d.Left),
                GridPos2d.Left,
                SidePos(GridPos2d.Right),
                GridPos2d.Right,
                RecursiveAmount + 1)
            .ToString();
    }

    public override string Part2()
    {
        return "*";
    }

    private long Recurse(
        Room room,
        GridPos2d startPos,
        GridPos2d startSide,
        GridPos2d endPos,
        GridPos2d endSide,
        int depth)
    {
        var key = (room, startPos, startSide, endPos, endSide, depth);
        if (_cache.TryGetValue(key, out var res))
        {
            return res;
        }

        var toVisit = new PriorityQueue<(GridPos2d, GridPos2d), long>();
        var seen = new HashSet<(GridPos2d, GridPos2d)>();
        toVisit.Enqueue((startPos, startSide), 0);
        while (toVisit.TryDequeue(out var cur, out var steps))
        {
            var (curPos, curSide) = cur;
            if (curPos == endPos && curSide == endSide)
            {
                _cache[key] = steps;
                return steps;
            }

            if (!seen.Add(cur))
            {
                continue;
            }

            foreach (var dir in Directions2d.Side)
            {
                var newPos = curPos;
                var newSide = dir;
                if (curSide == dir)
                {
                    newSide = -dir;
                    newPos = curPos + dir;
                }

                if (!room.Recursive.Contains(newPos))
                {
                    continue;
                }

                if (depth == 0)
                {
                    if (room.Mundane[newPos] == Blocked)
                    {
                        continue;
                    }

                    toVisit.Enqueue((newPos, newSide), steps + (newPos == curPos ? 0 : 1));
                }
                else
                {
                    var newSteps = newPos == curPos
                        ? Recurse(
                            _rooms[_rooms[room.Id].Recursive[newPos]],
                            SidePos(curSide),
                            curSide,
                            SidePos(newSide),
                            newSide,
                            depth - 1)
                        : 1;

                    if (newSteps > 0)
                    {
                        toVisit.Enqueue((newPos, newSide), steps + newSteps);
                    }
                }
            }
        }

        _cache[key] = -1;
        return -1;
    }

    private GridPos2d SidePos(GridPos2d side)
    {
        var room = _rooms[T];
        if (side == GridPos2d.Up)
        {
            return new(0, room.Recursive.Cols / 2);
        }

        if (side == GridPos2d.Right)
        {
            return new(room.Recursive.Rows / 2, room.Recursive.Cols - 1);
        }

        if (side == GridPos2d.Down)
        {
            return new(room.Recursive.Cols - 1, room.Recursive.Cols / 2);
        }

        if (side == GridPos2d.Left)
        {
            return new(room.Recursive.Rows / 2, 0);
        }

        throw new("Unexpected side.");
    }
}