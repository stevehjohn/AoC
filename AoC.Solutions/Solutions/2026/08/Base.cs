using AoC.Solutions.Extensions;
using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2026._08;

public abstract class Base : Solution
{
    public override string Description => "Word Pass";

    protected string Solve(long offset = 0)
    {
        var seed = Input[0].Split(": ")[1];

        var start = long.FastParse(Input[1].Split(": ")[1]) - 1 + offset;

        var length = int.Parse(Input[2].Split(": ")[1]);

        var password = new char[length];

        for (var i = 0; i < length; i++)
        {
            password[i] = GetChar(seed, start + i);
        }

        return new string(password);
    }

    private static char GetChar(string seed, long index)
    {
        while (index >= seed.Length)
        {
            var offset = index - seed.Length;

            var n = (long) ((Math.Sqrt(8.0 * offset + 1) + 1) / 2);

            var previous = n * (n - 1) / 2;

            index = 2 * n - 2 - (offset - previous);
        }

        return seed[(int) index];
    }
}