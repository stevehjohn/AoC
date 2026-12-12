using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._12;

[UsedImplicitly]
public class Part1 : Base
{
    private record Room(string[] Recursive, string[] Mundane);

    private readonly record struct Point(long X, long Y);

    private readonly record struct Edge(Point To, long Cost);

    private readonly record struct Path(Point From, Point To, long Cost);

    public override string GetAnswer()
    {
        return Solve(8).ToString();
    }

    protected long Solve(int expansions)
    {
        var rooms = Parse();

        long size = rooms['T'].Mundane.Length;

        var paths = new Dictionary<char, List<Path>>();

        foreach (var (name, room) in rooms)
        {
            paths[name] = BuildMundane(room.Mundane);
        }

        for (var depth = 0; depth <= expansions; depth++)
        {
            var next = new Dictionary<char, List<Path>>();

            foreach (var (name, room) in rooms)
            {
                next[name] = Expand(room.Recursive, paths, size);
            }

            size *= rooms['T'].Recursive.Length;

            paths = next;
        }

        var best = long.MaxValue;

        foreach (var path in paths['T'])
        {
            if ((path.From.X == 0 && path.To.X == size - 1) ||
                (path.To.X == 0 && path.From.X == size - 1))
            {
                best = Math.Min(best, path.Cost);
            }
        }

        return best;
    }

    private Dictionary<char, Room> Parse()
    {
        var rooms = new Dictionary<char, Room>();

        var lines = Input
            .Where(line => ! string.IsNullOrWhiteSpace(line))
            .ToArray();

        var index = 0;

        while (index < lines.Length)
        {
            var name = lines[index++][6];

            var recursive = new List<string>();

            var mundane = new List<string>();

            while (index < lines.Length &&
                   lines[index][0] != '#' &&
                   lines[index][0] != '.')
            {
                recursive.Add(lines[index++]);
            }

            while (index < lines.Length &&
                   (lines[index][0] == '#' ||
                    lines[index][0] == '.'))
            {
                mundane.Add(lines[index++]);
            }

            rooms.Add(name, new Room(
                recursive.ToArray(),
                mundane.ToArray()));
        }

        return rooms;
    }

    private List<Path> BuildMundane(string[] grid)
    {
        var size = grid.Length;

        var graph = new Dictionary<Point, List<Edge>>();

        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                if (grid[y][x] != '.')
                {
                    continue;
                }

                var point = new Point(x, y);

                if (x + 1 < size && grid[y][x + 1] == '.')
                {
                    AddEdge(graph, point, new Point(x + 1, y), 1);
                }

                if (y + 1 < size && grid[y + 1][x] == '.')
                {
                    AddEdge(graph, point, new Point(x, y + 1), 1);
                }
            }
        }

        return Compress(graph, size);
    }

    private List<Path> Expand(
        string[] grid,
        Dictionary<char, List<Path>> paths,
        long size)
    {
        var graph = new Dictionary<Point, List<Edge>>();

        for (var y = 0; y < grid.Length; y++)
        {
            for (var x = 0; x < grid[y].Length; x++)
            {
                var offsetX = x * size;

                var offsetY = y * size;

                foreach (var path in paths[grid[y][x]])
                {
                    var from = new Point(
                        path.From.X + offsetX,
                        path.From.Y + offsetY);

                    var to = new Point(
                        path.To.X + offsetX,
                        path.To.Y + offsetY);

                    AddEdge(graph, from, to, path.Cost);
                }
            }
        }

        // Connect doorways belonging to adjacent rooms.

        foreach (var point in graph.Keys)
        {
            if (point.X % size == size - 1)
            {
                var right = point with { X = point.X + 1 };

                if (graph.ContainsKey(right))
                {
                    AddEdge(graph, point, right, 1);
                }
            }

            if (point.Y % size == size - 1)
            {
                var down = point with { Y = point.Y + 1 };

                if (graph.ContainsKey(down))
                {
                    AddEdge(graph, point, down, 1);
                }
            }
        }

        return Compress(graph, size * grid.Length);
    }

    private List<Path> Compress(
        Dictionary<Point, List<Edge>> graph,
        long size)
    {
        var boundary = new List<Point>();

        foreach (var point in graph.Keys)
        {
            if (point.X == 0 ||
                point.Y == 0 ||
                point.X == size - 1 ||
                point.Y == size - 1)
            {
                boundary.Add(point);
            }
        }

        var paths = new List<Path>();

        for (var i = 0; i < boundary.Count - 1; i++)
        {
            var from = boundary[i];

            var distances = Dijkstra(graph, from);

            for (var j = i + 1; j < boundary.Count; j++)
            {
                var to = boundary[j];

                if (distances.TryGetValue(to, out var distance))
                {
                    paths.Add(new Path(from, to, distance));
                }
            }
        }

        return paths;
    }

    private Dictionary<Point, long> Dijkstra(
        Dictionary<Point, List<Edge>> graph,
        Point start)
    {
        var distances = new Dictionary<Point, long>();

        var queue = new PriorityQueue<Point, long>();

        distances[start] = 0;

        queue.Enqueue(start, 0);

        while (queue.TryDequeue(out var point, out var cost))
        {
            if (cost != distances[point])
            {
                continue;
            }

            foreach (var edge in graph[point])
            {
                var nextCost = cost + edge.Cost;

                if (distances.TryGetValue(edge.To, out var previous) &&
                    previous <= nextCost)
                {
                    continue;
                }

                distances[edge.To] = nextCost;

                queue.Enqueue(edge.To, nextCost);
            }
        }

        return distances;
    }

    private void AddEdge(
        Dictionary<Point, List<Edge>> graph,
        Point from,
        Point to,
        long cost)
    {
        if (! graph.TryGetValue(from, out var fromEdges))
        {
            fromEdges = [];

            graph.Add(from, fromEdges);
        }

        if (! graph.TryGetValue(to, out var toEdges))
        {
            toEdges = [];

            graph.Add(to, toEdges);
        }

        fromEdges.Add(new Edge(to, cost));

        toEdges.Add(new Edge(from, cost));
    }
}