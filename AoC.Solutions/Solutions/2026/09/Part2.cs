using System.Numerics;
using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._09;

[UsedImplicitly]
public class Part2 : Base
{
    private const int All = 0b111111;

    private static readonly int[] Costs = [2, 3, 5, 7, 11, 13];

    private static readonly int[] Connections =
    [
        0b110001,
        0b010110,
        0b001101,
        0b101010
    ];

    public override string GetAnswer()
    {
        var height = Input.Length;

        var width = Input[0].Length;

        var stride = width + 2;

        var cells = new int[stride * (height + 2)];

        var active = new List<int>();

        int[] offsets = [-stride, 1, stride, -1];

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var index = (y + 1) * stride + x + 1;

                cells[index] = Input[y][x] switch
                {
                    '|' => 1 << 0,
                    '-' => 1 << 1,
                    'F' => 1 << 2,
                    '7' => 1 << 3,
                    'L' => 1 << 4,
                    'J' => 1 << 5,
                    '.' => All,
                    '#' => 0,
                    _ => throw new InvalidOperationException()
                };

                if (cells[index] != 0)
                {
                    active.Add(index);
                }
            }
        }

        var solution = Solve(cells) ?? throw new InvalidOperationException("No solution");

        var total = 0L;

        foreach (var index in active)
        {
            var x = index % stride - 1;

            var y = index / stride - 1;

            var cost = Costs[BitOperations.TrailingZeroCount(solution[index])];

            total += cost * (1L + y + 1000L * x);
        }

        return total.ToString();

        int[] Solve(int[] board)
        {
            if (! Propagate(board))
            {
                return null;
            }

            var best = -1;

            var minimum = 7;

            foreach (var index in active)
            {
                var count = BitOperations.PopCount((uint) board[index]);

                if (count > 1 && count < minimum)
                {
                    best = index;
                    
                    minimum = count;

                    if (count == 2)
                    {
                        break;
                    }
                }
            }

            if (best == -1)
            {
                return board;
            }

            var candidates = board[best];

            while (candidates != 0)
            {
                var candidate = candidates & -candidates;
                
                candidates ^= candidate;

                var copy = (int[]) board.Clone();
                
                copy[best] = candidate;

                var result = Solve(copy);

                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        bool Propagate(int[] board)
        {
            var queue = new Queue<int>(active);
            
            var queued = new bool[board.Length];

            foreach (var index in active)
            {
                queued[index] = true;
            }

            var parent = new int[board.Length];
            
            var size = new int[board.Length];

            while (true)
            {
                while (queue.TryDequeue(out var index))
                {
                    queued[index] = false;

                    var previous = board[index];
                    
                    var candidates = previous;

                    for (var d = 0; d < 4; d++)
                    {
                        var neighbour = board[index + offsets[d]];

                        var opposite = Connections[d ^ 2];

                        if ((neighbour & opposite) == 0)
                        {
                            candidates &= ~Connections[d];
                        }
                        else if ((neighbour & ~opposite) == 0)
                        {
                            candidates &= Connections[d];
                        }
                    }

                    if (candidates == 0)
                    {
                        return false;
                    }

                    if (candidates != previous)
                    {
                        board[index] = candidates;
                        
                        EnqueueNeighbours(index);
                    }
                }

                foreach (var index in active)
                {
                    parent[index] = index;
                    
                    size[index] = 1;
                }

                foreach (var index in active)
                {
                    for (var d = 1; d <= 2; d++)
                    {
                        if ((board[index] & ~Connections[d]) != 0)
                        {
                            continue;
                        }

                        var next = index + offsets[d];

                        var a = Find(index);
                        
                        var b = Find(next);

                        if (a == b)
                        {
                            if (size[a] != active.Count)
                            {
                                return false;
                            }
                        }
                        else
                        {
                            if (size[a] < size[b])
                            {
                                (a, b) = (b, a);
                            }

                            parent[b] = a;
                            
                            size[a] += size[b];
                        }
                    }
                }

                foreach (var index in active)
                {
                    for (var d = 1; d <= 2; d++)
                    {
                        var connection = Connections[d];

                        var candidates = board[index];

                        if ((candidates & connection) == 0 || (candidates & ~connection) == 0)
                        {
                            continue;
                        }

                        var next = index + offsets[d];
                        
                        var root = Find(index);

                        if (root != Find(next) || size[root] == active.Count)
                        {
                            continue;
                        }

                        board[index] &= ~connection;
                        
                        board[next] &= ~Connections[d ^ 2];

                        if (board[index] == 0 || board[next] == 0)
                        {
                            return false;
                        }

                        Enqueue(index);
                        
                        Enqueue(next);

                        EnqueueNeighbours(index);
                        
                        EnqueueNeighbours(next);
                    }
                }

                if (queue.Count == 0)
                {
                    return true;
                }
            }

            int Find(int index)
            {
                while (parent[index] != index)
                {
                    parent[index] = parent[parent[index]];
                    
                    index = parent[index];
                }

                return index;
            }

            void Enqueue(int index)
            {
                if (board[index] != 0 && ! queued[index])
                {
                    queue.Enqueue(index);
                    
                    queued[index] = true;
                }
            }

            void EnqueueNeighbours(int index)
            {
                foreach (var offset in offsets)
                {
                    Enqueue(index + offset);
                }
            }
        }
    }
}