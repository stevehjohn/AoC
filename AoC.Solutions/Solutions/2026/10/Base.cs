using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2026._10;

public abstract class Base : Solution
{
    public override string Description => "Icy expanse";

    protected static readonly (int X, int Y)[] Directions =
    [
        (0, -1),
        (0, 1),
        (-1, 0),
        (1, 0)
    ];

    protected int Width;

    public override string GetAnswer()
    {
        var input = Input.AsSpan();

        var startIndex = 0;

        var result = 1L;

        for (var endIndex = 0; endIndex <= input.Length; endIndex++)
        {
            if (endIndex == input.Length || string.IsNullOrWhiteSpace(input[endIndex]))
            {
                if (endIndex > startIndex)
                {
                    result *= ProcessRegion(input[startIndex..endIndex]);
                }

                startIndex = endIndex + 1;
            }
        }

        return result.ToString();
    }

    protected abstract long ProcessRegion(ReadOnlySpan<string> region);

    protected int[] BuildDistanceMap(ReadOnlySpan<string> region)
    {
        Width = region[0].Length;
        
        var distances = new int[Width * region.Length];

        Array.Fill(distances, -1);

        var queue = new Queue<(int X, int Y)>();

        for (var y = 0; y < region.Length; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                if (region[y][x] == 'S')
                {
                    distances[y * Width + x] = 0;
                    
                    queue.Enqueue((x, y));
                }
            }
        }

        while (queue.TryDequeue(out var current))
        {
            var distance = distances[current.Y * Width + current.X];

            foreach (var (dx, dy) in Directions)
            {
                var nx = current.X + dx;
                
                var ny = current.Y + dy;

                var index = ny * Width + nx;

                if (distances[index] != -1 || region[ny][nx] == '#')
                {
                    continue;
                }

                distances[index] = distance + 1;

                queue.Enqueue((nx, ny));
            }
        }

        return distances;
    }

    protected static int[] FindRobots(ReadOnlySpan<string> region)
    {
        var width = region[0].Length;
        
        var robots = new List<int>();

        for (var y = 0; y < region.Length; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (region[y][x] == '@')
                {
                    robots.Add(y * width + x);
                }
            }
        }

        return [.. robots];
    }
}