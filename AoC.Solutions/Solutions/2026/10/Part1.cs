using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._10;

[UsedImplicitly]
public class Part1 : Base
{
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

    private static long ProcessRegion(ReadOnlySpan<string> region)
    {
        var result = 0L;

        for (var y = 0; y < region.Length; y++)
        {
            for (var x = 0; x < region[y].Length; x++)
            {
                if (region[y][x] == '@')
                {
                    result += FindShelter(region, x, y);
                }
            }
        }

        return result;
    }

    private static long FindShelter(ReadOnlySpan<string> region, int x, int y)
    {
        var width = region[0].Length;
        
        var visited = new bool[width * region.Length];
        
        var queue = new Queue<(int X, int Y, int Steps)>();

        queue.Enqueue((x, y, 0));
        
        visited[y * width + x] = true;

        ReadOnlySpan<(int X, int Y)> directions =
        [
            (0, -1),
            (0, 1),
            (-1, 0),
            (1, 0)
        ];

        while (queue.TryDequeue(out var current))
        {
            if (region[current.Y][current.X] == 'S')
            {
                return current.Steps;
            }

            foreach (var (dx, dy) in directions)
            {
                var nx = current.X + dx;
                
                var ny = current.Y + dy;
                
                var index = ny * width + nx;

                if (visited[index] || region[ny][nx] == '#')
                {
                    continue;
                }

                visited[index] = true;
                
                queue.Enqueue((nx, ny, current.Steps + 1));
            }
        }

        throw new InvalidOperationException("No shelter found.");
    }
}