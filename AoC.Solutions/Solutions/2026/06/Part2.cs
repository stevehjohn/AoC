using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._06;

[UsedImplicitly]
public class Part2 : Base
{
    public override string GetAnswer()
    {
        ParseInput();

        var distances = GetDistances(2026);

        var d1 = distances[1];

        var d2 = distances[2];

        var d3 = distances[3];

        for (var dx = -d1; dx <= d1; dx++)
        {
            var dy = d1 - Math.Abs(dx);

            var x = 47 + dx;

            foreach (var y in new[] { 30 + dy, 30 - dy })
            {
                if (Math.Abs(x - 29) + Math.Abs(y - 59) == d2 && Math.Abs(x - 56) + Math.Abs(y - 35) == d3)
                {
                    return $"{x},{y}";
                }
            }
        }

        return "Unknown";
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