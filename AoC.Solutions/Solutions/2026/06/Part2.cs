using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._06;

[UsedImplicitly]
public class Part2 : Base
{
    public override string GetAnswer()
    {
        ParseInput();

        var size = (int) Math.Sqrt(Lights.Count);

        var corners = Lights.Values
            .Where(l => l.Connections.Count == 2)
            .Select(l => l.Id)
            .ToArray();

        var fromA = GetDistances(corners[0]);
        
        var b = corners.First(c => fromA[c] == size - 1);
        
        var fromB = GetDistances(b);

        var p1 = Position(1, fromA, fromB, size);
        
        var p2 = Relative(Position(2, fromA, fromB, size), p1);
        
        var p3 = Relative(Position(3, fromA, fromB, size), p1);
        
        var target = Relative(Position(2026, fromA, fromB, size), p1);

        for (var swap = 0; swap < 2; swap++)
        {
            for (var sx = -1; sx <= 1; sx += 2)
            {
                for (var sy = -1; sy <= 1; sy += 2)
                {
                    if (Transform(p2, swap, sx, sy) != (-18, 29) || Transform(p3, swap, sx, sy) != (9, 5))
                    {
                        continue;
                    }

                    var (x, y) = Transform(target, swap, sx, sy);

                    return $"{47 + x},{30 + y}";
                }
            }
        }

        return "Unknown";
    }

    private static (int X, int Y) Position(int id, Dictionary<int, int> fromA, Dictionary<int, int> fromB, int size)
    {
        var x = (fromA[id] - fromB[id] + size - 1) / 2;

        return (x, fromA[id] - x);
    }

    private static (int X, int Y) Relative((int X, int Y) p, (int X, int Y) origin)
    {
        return (p.X - origin.X, p.Y - origin.Y);
    }

    private static (int X, int Y) Transform((int X, int Y) p, int swap, int sx, int sy)
    {
        return swap == 0
            ? (p.X * sx, p.Y * sy)
            : (p.Y * sx, p.X * sy);
    }

    private Dictionary<int, int> GetDistances(int start)
    {
        var distances = new Dictionary<int, int>
        {
            [start] = 0
        };

        var queue = new Queue<int>();

        queue.Enqueue(start);

        while (queue.TryDequeue(out var id))
        {
            foreach (var neighbour in Lights[id].Connections)
            {
                if (distances.TryAdd(neighbour, distances[id] + 1))
                {
                    queue.Enqueue(neighbour);
                }
            }
        }

        return distances;
    }
}