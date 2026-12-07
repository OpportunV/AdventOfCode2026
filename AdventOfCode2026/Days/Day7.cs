using Common.Extensions;
using Common.Models;
using Microsoft.Z3;

namespace AdventOfCode2026.Days;

public class Day7 : Day
{
    private readonly Dictionary<string, HashSet<Expr>> _points = new();
    private readonly Dictionary<string, GridPos2d> _calculated = new();
    private readonly Dictionary<string, RealExpr> _expressions = new();

    private const string Target1 = "SHOVEL";
    private const string Target2 = "X";

    public Day7()
    {
        var splits = GetInput()
            .Select(line => line.Split(" ", 2));

        foreach (var split in splits)
        {
            _points.TryAdd(split[0], []);

            if (split[1].Contains("at"))
            {
                var nums = split[1].GetNumbers<int>();
                _points[split[0]].Add(new At(new(nums[0], nums[1])));
            }

            if (split[1].Contains("from"))
            {
                var target = split[1].Split()[^1];
                var nums = split[1].GetNumbers<int>();
                var delta = new GridPos2d(nums[0], nums[1]);
                _points[split[0]].Add(new From(target, delta));
            }

            if (split[1].Contains("between"))
            {
                var parts = split[1].Split();
                var first = parts[^1];
                var second = parts[^3];
                _points[split[0]].Add(new Between(first, second));
            }
        }
    }

    public override string Part1()
    {
        Recurse(Target1);
        var targetPos = _calculated[Target1];
        return $"{targetPos.Row},{targetPos.Col}";
    }

    public override string Part2()
    {
        using var ctx = new Context();
        var solver = ctx.MkSolver();

        foreach (var (point, expressions) in _points)
        {
            foreach (var expr in expressions)
            {
                var row = GetConst($"{point}R", ctx);
                var col = GetConst($"{point}C", ctx);
                switch (expr)
                {
                    case At at:
                        solver.Add(ctx.MkEq(row, ctx.MkInt(at.Pos.Row)));
                        solver.Add(ctx.MkEq(col, ctx.MkInt(at.Pos.Col)));
                        break;
                    case From from:
                        solver.Add(
                            ctx.MkEq(
                                row,
                                ctx.MkAdd(GetConst($"{from.Target}R", ctx), ctx.MkInt(from.Delta.Row))));
                        solver.Add(
                            ctx.MkEq(
                                col,
                                ctx.MkAdd(GetConst($"{from.Target}C", ctx), ctx.MkInt(from.Delta.Col))));
                        break;
                    case Between between:
                        solver.Add(
                            ctx.MkEq(
                                ctx.MkMul(ctx.MkInt(2), row),
                                ctx.MkAdd(GetConst($"{between.First}R", ctx), GetConst($"{between.Second}R", ctx))));
                        solver.Add(
                            ctx.MkEq(
                                ctx.MkMul(ctx.MkInt(2), col),
                                ctx.MkAdd(GetConst($"{between.First}C", ctx), GetConst($"{between.Second}C", ctx))));
                        break;
                }
            }
        }

        solver.Check();

        return $"{solver.Model.Eval(GetConst($"{Target2}R", ctx))},{solver.Model.Eval(GetConst($"{Target2}C", ctx))}";
    }

    private RealExpr GetConst(string name, Context ctx)
    {
        if (!_expressions.ContainsKey(name))
        {
            _expressions[name] = ctx.MkRealConst(name);
        }

        return _expressions[name];
    }

    private void Recurse(string target)
    {
        foreach (var input in _points[target])
        {
            switch (input)
            {
                case At at:
                    _calculated[target] = at.Pos;
                    break;
                case From from:
                    if (!_calculated.TryGetValue(from.Target, out _))
                    {
                        Recurse(from.Target);
                    }

                    _calculated[target] = _calculated[from.Target] + from.Delta;
                    break;
                case Between between:
                    if (!_calculated.TryGetValue(between.First, out _))
                    {
                        Recurse(between.First);
                    }

                    if (!_calculated.TryGetValue(between.Second, out _))
                    {
                        Recurse(between.Second);
                    }

                    var res = _calculated[between.First] + _calculated[between.Second];
                    _calculated[target] = new(res.Row / 2, res.Col / 2);
                    break;
            }
        }
    }

    private abstract record Expr;

    private record At(GridPos2d Pos) : Expr;

    private record From(string Target, GridPos2d Delta) : Expr;

    private record Between(string First, string Second) : Expr;
}