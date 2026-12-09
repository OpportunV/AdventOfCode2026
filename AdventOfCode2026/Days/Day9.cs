using Common.Models;

namespace AdventOfCode2026.Days;

public class Day9 : Day
{
    private readonly Dictionary<char, long> _costs = new()
    {
        [V] = 2,
        [H] = 3,
        [F] = 5,
        [S] = 7,
        [L] = 11,
        [J] = 13,
    };

    private readonly Grid<char> _grid;

    private readonly HashSet<char> _goesUp = [V, L, J];
    private readonly HashSet<char> _goesDown = [V, F, S];
    private readonly HashSet<char> _goesLeft = [H, S, J];
    private readonly HashSet<char> _goesRight = [H, L, F];
    private readonly int _totalTraces;

    private const long ColCostMult = 1000;
    private const char Damaged = '.';
    private const char Obs = '#';
    private const char V = '|';
    private const char H = '-';
    private const char F = 'F';
    private const char S = '7';
    private const char L = 'L';
    private const char J = 'J';

    public Day9()
    {
        _grid = new(
            GetInput()
                .Select(line => line.ToCharArray())
                .ToArray());
        _totalTraces = _grid.Flatten().Count(item => item.Value != Obs);
    }

    public override string Part1()
    {
        bool changed;
        do
        {
            changed = false;
            foreach (var (val, pos) in _grid.Flatten())
            {
                if (val != Damaged)
                {
                    continue;
                }
        
                var canGoUp = CanGoUp(pos);
                var canGoDown = CanGoDown(pos);
                var canGoLeft = CanGoLeft(pos);
                var canGoRight = CanGoRight(pos);
                if (TryFit(canGoUp, canGoDown, canGoLeft, canGoRight, out var res))
                {
                    changed = true;
                    _grid[pos] = res;
                }
            }
        } while (changed);

        return GetPrintTime().ToString();
    }

    public override string Part2()
    {
        bool changed;
        do
        {
            changed = false;
            foreach (var (val, pos) in _grid.Flatten())
            {
                if (val != Damaged)
                {
                    continue;
                }

                var canGoUp = CanGoUp(pos);
                var canGoDown = CanGoDown(pos);
                var canGoLeft = CanGoLeft(pos);
                var canGoRight = CanGoRight(pos);

                Guess(pos, ref canGoUp, ref canGoDown, ref canGoLeft, ref canGoRight);

                if (TryFit(canGoUp, canGoDown, canGoLeft, canGoRight, out var res))
                {
                    changed = true;
                    _grid[pos] = res;
                }
            }
        } while (changed);

        return GetPrintTime().ToString();
    }

    private void Guess(GridPos2d pos, ref bool? canGoUp, ref bool? canGoDown, ref bool? canGoLeft, ref bool? canGoRight)
    {
        if (canGoUp == true)
        {
            if (!CheckLoop(pos, GridPos2d.Up, GridPos2d.Right))
            {
                canGoRight = false;
            }

            if (!CheckLoop(pos, GridPos2d.Up, GridPos2d.Down))
            {
                canGoDown = false;
            }

            if (!CheckLoop(pos, GridPos2d.Up, GridPos2d.Left))
            {
                canGoLeft = false;
            }
        }

        if (canGoRight == true)
        {
            if (!CheckLoop(pos, GridPos2d.Right, GridPos2d.Down))
            {
                canGoDown = false;
            }

            if (!CheckLoop(pos, GridPos2d.Right, GridPos2d.Left))
            {
                canGoLeft = false;
            }

            if (!CheckLoop(pos, GridPos2d.Right, GridPos2d.Up))
            {
                canGoUp = false;
            }
        }

        if (canGoDown == true)
        {
            if (!CheckLoop(pos, GridPos2d.Down, GridPos2d.Left))
            {
                canGoLeft = false;
            }

            if (!CheckLoop(pos, GridPos2d.Down, GridPos2d.Up))
            {
                canGoUp = false;
            }

            if (!CheckLoop(pos, GridPos2d.Down, GridPos2d.Right))
            {
                canGoRight = false;
            }
        }

        if (canGoLeft == true)
        {
            if (!CheckLoop(pos, GridPos2d.Left, GridPos2d.Up))
            {
                canGoUp = false;
            }

            if (!CheckLoop(pos, GridPos2d.Left, GridPos2d.Right))
            {
                canGoRight = false;
            }

            if (!CheckLoop(pos, GridPos2d.Left, GridPos2d.Down))
            {
                canGoDown = false;
            }
        }
    }

    private bool CheckLoop(GridPos2d pos, GridPos2d dirTo, GridPos2d dirFrom)
    {
        var cur = pos + dirTo;
        var prev = pos;
        var counter = 2;
        while (true)
        {
            if (cur == pos + dirFrom)
            {
                break;
            }

            var chr = GetAt(cur);
            if (chr == Damaged)
            {
                break;
            }

            counter++;
            var next = GetNextPos(cur, prev);
            prev = cur;
            cur = next;
        }

        return cur != pos + dirFrom || counter == _totalTraces;
    }

    private GridPos2d GetNextPos(GridPos2d curPos, GridPos2d prevPos)
    {
        var cur = _grid[curPos];
        var delta = curPos - prevPos;

        switch (cur)
        {
            case V:
            case H:
                return curPos + delta;
            case F:
                return delta == GridPos2d.Up ? curPos + GridPos2d.Right : curPos + GridPos2d.Down;
            case S:
                return delta == GridPos2d.Right ? curPos + GridPos2d.Down : curPos + GridPos2d.Left;
            case L:
                return delta == GridPos2d.Left ? curPos + GridPos2d.Up : curPos + GridPos2d.Right;
            case J:
                return delta == GridPos2d.Down ? curPos + GridPos2d.Left : curPos + GridPos2d.Up;
            default:
                throw new("Grid should be filled by now.");
        }
    }

    private bool TryFit(bool? canGoUp, bool? canGoDown, bool? canGoLeft, bool? canGoRight, out char res)
    {
        if (canGoUp == true && canGoDown == true || canGoLeft == false && canGoRight == false)
        {
            res = V;
            return true;
        }

        if (canGoLeft == true && canGoRight == true || canGoUp == false && canGoDown == false)
        {
            res = H;
            return true;
        }

        if (canGoRight == true && canGoDown == true || canGoLeft == false && canGoUp == false)
        {
            res = F;
            return true;
        }

        if (canGoLeft == true && canGoDown == true || canGoRight == false && canGoUp == false)
        {
            res = S;
            return true;
        }

        if (canGoUp == true && canGoRight == true || canGoDown == false && canGoLeft == false)
        {
            res = L;
            return true;
        }

        if (canGoUp == true && canGoLeft == true || canGoDown == false && canGoRight == false)
        {
            res = J;
            return true;
        }

        res = Damaged;
        return false;
    }

    private bool? CanGoUp(GridPos2d pos)
    {
        var up = GetAt(pos + GridPos2d.Up);
        if (_goesDown.Contains(up))
        {
            return true;
        }

        if (up != Damaged)
        {
            return false;
        }

        return null;
    }

    private bool? CanGoDown(GridPos2d pos)
    {
        var down = GetAt(pos + GridPos2d.Down);
        if (_goesUp.Contains(down))
        {
            return true;
        }

        if (down != Damaged)
        {
            return false;
        }

        return null;
    }

    private bool? CanGoLeft(GridPos2d pos)
    {
        var left = GetAt(pos + GridPos2d.Left);
        if (_goesRight.Contains(left))
        {
            return true;
        }

        if (left != Damaged)
        {
            return false;
        }

        return null;
    }

    private bool? CanGoRight(GridPos2d pos)
    {
        var right = GetAt(pos + GridPos2d.Right);
        if (_goesLeft.Contains(right))
        {
            return true;
        }

        if (right != Damaged)
        {
            return false;
        }

        return null;
    }

    private char GetAt(GridPos2d pos)
    {
        return _grid.Contains(pos) ? _grid[pos] : Obs;
    }

    private long GetPrintTime()
    {
        var total = 0L;
        foreach (var (val, pos) in _grid.Flatten().Where(item => _costs.ContainsKey(item.Value)))
        {
            total += _costs[val] * (1 + pos.Row + ColCostMult * pos.Col);
        }

        return total;
    }
}