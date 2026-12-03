using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2026._03;

public abstract class Base : Solution
{
    public override string Description => "Foggy Forest";

    protected string Solve(bool allowRotation)
    {
        var height = Input.Length;

        var width = Input[0].Length;

        var count = 0;

        for (var y = 0; y < height - 1; y++)
        {
            for (var x = 0; x < width - 1; x++)
            {
                if (Input[y][x] != '#')
                {
                    continue;
                }

                var maxDx = Math.Min(width - x, height - y) - 1;

                for (var dx = 1; dx <= maxDx; dx++)
                {
                    var maxDy = allowRotation
                        ? Math.Min(x, height - y - dx - 1)
                        : 0;

                    for (var dy = 0; dy <= maxDy; dy++)
                    {
                        if (Input[y + dy][x + dx] == '#' && Input[y + dx][x - dy] == '#' && Input[y + dx + dy][x + dx - dy] == '#')
                        {
                            count++;
                        }
                    }
                }
            }
        }

        return count.ToString();
    }
}