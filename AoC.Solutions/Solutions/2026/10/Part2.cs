using AoC.Solutions.Exceptions;
using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._10;

[UsedImplicitly]
public class Part2 : Base
{
    private int[] _distanceMap;

    private readonly PriorityQueue<(int[] Positions, int Steps), int> _queue = new();

    private readonly Dictionary<string, int> _visited = new();

    protected override long ProcessRegion(ReadOnlySpan<string> region)
    {
        _distanceMap = BuildDistanceMap(region);

        var positions = FindRobots(region);

        _queue.Clear();
        
        _visited.Clear();

        _visited[string.Join(",", positions)] = 0;

        _queue.Enqueue((positions, 0), positions.Max(p => _distanceMap[p]));

        while (_queue.TryDequeue(out var item, out var priority))
        {
            if (priority == item.Steps)
            {
                return item.Steps;
            }

            if (_visited[string.Join(",", item.Positions)] < item.Steps)
            {
                continue;
            }

            AddMovesToQueue(item.Positions, item.Steps);
        }

        throw new PuzzleException("No solution");
    }

    private void AddMovesToQueue(int[] robots, int steps)
    {
        steps++;

        foreach (var direction in Directions)
        {
            var cost = 0;
            
            var positions = new int[robots.Length];

            for (var i = 0; i < robots.Length; i++)
            {
                var newPosition = robots[i] + direction.X + direction.Y * Width;

                if (_distanceMap[newPosition] == -1)
                {
                    newPosition = robots[i];
                }

                positions[i] = newPosition;

                cost = Math.Max(cost, _distanceMap[newPosition]);
            }

            var key = string.Join(",", positions);

            if (_visited.TryGetValue(key, out var previous) && previous <= steps)
            {
                continue;
            }

            _visited[key] = steps;

            _queue.Enqueue((positions, steps), steps + cost);
        }
    }
}