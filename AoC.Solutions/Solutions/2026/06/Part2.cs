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

        var p1 = Position(1);
        
        var p2 = Position(2);
        
        var p3 = Position(3);
        
        var target = Position(2026);

        for (var swap = 0; swap < 2; swap++)
        {
            for (var sx = -1; sx <= 1; sx += 2)
            {
                for (var sy = -1; sy <= 1; sy += 2)
                {
                    var a = Transform(p1);

                    var dx = 47 - a.X;
                    
                    var dy = 30 - a.Y;

                    if (Absolute(p2) == (29, 59) && Absolute(p3) == (56, 35))
                    {
                        var result = Absolute(target);

                        return $"{result.X},{result.Y}";
                    }

                    continue;

                    (int X, int Y) Absolute((int X, int Y) p)
                    {
                        var t = Transform(p);

                        return (t.X + dx, t.Y + dy);
                    }

                    (int X, int Y) Transform((int X, int Y) p)
                    {
                        return swap == 0
                            ? (p.X * sx, p.Y * sy)
                            : (p.Y * sx, p.X * sy);
                    }
                }
            }
        }

        return "Unknown";

        (int X, int Y) Position(int id)
        {
            var x = (fromA[id] - fromB[id] + size - 1) / 2;
            var y = fromA[id] - x;

            return (x, y);
        }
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