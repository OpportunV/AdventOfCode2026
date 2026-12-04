using Common.Models;

namespace AdventOfCode2026.Days;

public class Day3 : Day
{
    private readonly HashSet<GridPos2d> _trees;
    private const char Tree = '#';

    public Day3()
    {
        var grid = new Grid<char>([.. GetInput().Select(line => line.ToArray())]);
        _trees = grid
            .Flatten()
            .Where(item => item.Value == Tree)
            .Select(tree => tree.Pos)
            .ToHashSet();
    }

    public override string Part1()
    {
        var total = 0;
        foreach (var tree1 in _trees)
        {
            foreach (var tree2 in _trees)
            {
                var delta = tree2 - tree1;
                if (delta.Row <= 0
                    || tree1.Col != tree2.Col)
                {
                    continue;
                }

                if (_trees.Contains(tree2 with { Col = tree1.Col + delta.Row })
                    && _trees.Contains(tree1 with { Col = tree1.Col + delta.Row }))
                {
                    total++;
                }
            }
        }

        return total.ToString();
    }

    public override string Part2()
    {
        var total = 0;
        foreach (var tree1 in _trees)
        {
            foreach (var tree2 in _trees)
            {
                if (tree1 == tree2)
                {
                    continue;
                }

                var delta = tree2 - tree1;

                if (_trees.Contains(new(tree2.Row + delta.Col, tree2.Col - delta.Row))
                    && _trees.Contains(new(tree1.Row + delta.Col, tree1.Col - delta.Row)))
                {
                    total++;
                }
            }
        }

        total /= 4;

        return total.ToString();
    }
}