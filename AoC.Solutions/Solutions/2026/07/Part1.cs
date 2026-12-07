using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._07;

[UsedImplicitly]
public class Part1 : Base
{
    private abstract record Instruction;

    private record Absolute(long X, long Y) : Instruction;

    private record Relative(long X, long Y, string From) : Instruction;

    private record Between(string A, string B) : Instruction;

    public override string GetAnswer()
    {
        return Solve();
    }

    protected string Solve(string end = "SHOVEL")
    {
        var instructions = new Dictionary<string, Instruction>();

        var cache = new Dictionary<string, (long X, long Y)>();

        foreach (var line in Input)
        {
            var parts = line.Split(' ');

            var name = parts[0];

            instructions[name] = parts[2] switch
            {
                "at" => ParseAbsolute(parts[3]),
                "between" => new Between(parts[3], parts[5]),
                _ => ParseRelative(parts[2], parts[4])
            };
        }

        var (x, y) = Resolve(end);

        return $"{x},{y}";

        (long X, long Y) Resolve(string name)
        {
            if (cache.TryGetValue(name, out var result))
            {
                return result;
            }

            result = instructions[name] switch
            {
                Absolute(var iX, var iY) => (iX, iY),

                Relative(var iX, var iY, var from) => Add(Resolve(from), (iX, iY)),

                Between(var a, var b) => Midpoint(Resolve(a), Resolve(b)),

                _ => throw new InvalidOperationException()
            };

            return cache[name] = result;
        }
    }

    private static Absolute ParseAbsolute(string value)
    {
        var (x, y) = ParseCoordinates(value);

        return new Absolute(x, y);
    }

    private static Relative ParseRelative(string value, string from)
    {
        var (x, y) = ParseCoordinates(value);

        return new Relative(x, y, from);
    }

    private static (long X, long Y) ParseCoordinates(string value)
    {
        var span = value.AsSpan();

        var comma = span.IndexOf(',');

        return (long.Parse(span[..comma]), long.Parse(span[(comma + 1)..]));
    }

    private static (long X, long Y) Add((long X, long Y) a, (long X, long Y) b)
    {
        return (a.X + b.X, a.Y + b.Y);
    }

    private static (long X, long Y) Midpoint((long X, long Y) a, (long X, long Y) b)
    {
        return ((a.X + b.X) / 2, (a.Y + b.Y) / 2);
    }
}