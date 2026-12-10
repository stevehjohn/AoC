using System.Numerics;
using AoC.Solutions.Exceptions;
using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2026._09;

public abstract class Base : Solution
{
    public override string Description => "Peaceful parlour";

    private const int All = 0b111111;

    private static readonly int[] Costs = [2, 3, 5, 7, 11, 13];

    private static readonly int[] Connections =
    [
        0b110001,
        0b010110,
        0b001101,
        0b101010
    ];

    private readonly List<int> _active = [];

    private int[] _offsets;

    private int _stride;
    
    protected long Solve(bool complete)
    {
        var board = Initialise();

        if (complete)
        {
            board = Search(board) ?? throw new PuzzleException("No solution");
        }
        else
        {
            var (queue, queued) = InitialiseQueue(board);

            if (! PropagateLocal(board, queue, queued))
            {
                throw new PuzzleException("No solution");
            }
        }

        return CalculateCost(board);
    }

    private int[] Initialise()
    {
        var height = Input.Length;

        var width = Input[0].Length;

        _stride = width + 2;

        _offsets = [-_stride, 1, _stride, -1];

        _active.Clear();

        var board = new int[_stride * (height + 2)];

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var index = (y + 1) * _stride + x + 1;

                board[index] = Input[y][x] switch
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

                if (board[index] != 0)
                {
                    _active.Add(index);
                }
            }
        }

        return board;
    }

    private long CalculateCost(int[] board)
    {
        var total = 0L;

        foreach (var index in _active)
        {
            var mask = board[index];

            if (! BitOperations.IsPow2(mask))
            {
                continue;
            }

            var x = index % _stride - 1;

            var y = index / _stride - 1;

            var cost = Costs[BitOperations.TrailingZeroCount(mask)];

            total += cost * (1L + y + 1000L * x);
        }

        return total;
    }

    private int[] Search(int[] board)
    {
        if (! Propagate(board))
        {
            return null;
        }

        var best = FindBestCandidate(board);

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

            var result = Search(copy);

            if (result != null)
            {
                return result;
            }
        }

        return null;
    }

    private int FindBestCandidate(int[] board)
    {
        var best = -1;

        var minimum = 7;

        foreach (var index in _active)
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

        return best;
    }

    private bool Propagate(int[] board)
    {
        var (queue, queued) = InitialiseQueue(board);

        var parent = new int[board.Length];

        var size = new int[board.Length];

        while (true)
        {
            if (! PropagateLocal(board, queue, queued))
            {
                return false;
            }

            if (! BuildComponents(board, parent, size))
            {
                return false;
            }

            if (! EliminateLoops(board, parent, size, queue, queued))
            {
                return false;
            }

            if (queue.Count == 0)
            {
                return true;
            }
        }
    }

    private bool PropagateLocal(int[] board, Queue<int> queue, bool[] queued)
    {
        while (queue.TryDequeue(out var index))
        {
            queued[index] = false;

            var previous = board[index];

            var candidates = previous;

            for (var d = 0; d < 4; d++)
            {
                var neighbour = board[index + _offsets[d]];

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

                EnqueueNeighbours(board, index, queue, queued);
            }
        }

        return true;
    }

    private bool BuildComponents(int[] board, int[] parent, int[] size)
    {
        foreach (var index in _active)
        {
            parent[index] = index;

            size[index] = 1;
        }

        foreach (var index in _active)
        {
            for (var d = 1; d <= 2; d++)
            {
                if ((board[index] & ~Connections[d]) != 0)
                {
                    continue;
                }

                var next = index + _offsets[d];

                var a = Find(parent, index);

                var b = Find(parent, next);

                if (a == b)
                {
                    if (size[a] != _active.Count)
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

        return true;
    }

    private bool EliminateLoops(int[] board, int[] parent, int[] size, Queue<int> queue, bool[] queued)
    {
        foreach (var index in _active)
        {
            for (var d = 1; d <= 2; d++)
            {
                var connection = Connections[d];

                var candidates = board[index];

                if ((candidates & connection) == 0 || (candidates & ~connection) == 0)
                {
                    continue;
                }

                var next = index + _offsets[d];

                var root = Find(parent, index);

                if (root != Find(parent, next) || size[root] == _active.Count)
                {
                    continue;
                }

                board[index] &= ~connection;

                board[next] &= ~Connections[d ^ 2];

                if (board[index] == 0 || board[next] == 0)
                {
                    return false;
                }

                Enqueue(board, index, queue, queued);

                Enqueue(board, next, queue, queued);

                EnqueueNeighbours(board, index, queue, queued);

                EnqueueNeighbours(board, next, queue, queued);
            }
        }

        return true;
    }

    private static int Find(int[] parent, int index)
    {
        while (parent[index] != index)
        {
            parent[index] = parent[parent[index]];

            index = parent[index];
        }

        return index;
    }

    private (Queue<int> Queue, bool[] Queued) InitialiseQueue(int[] board)
    {
        var queue = new Queue<int>(_active);

        var queued = new bool[board.Length];

        foreach (var index in _active)
        {
            queued[index] = true;
        }

        return (queue, queued);
    }

    private static void Enqueue(int[] board, int index, Queue<int> queue, bool[] queued)
    {
        if (board[index] != 0 && ! queued[index])
        {
            queue.Enqueue(index);

            queued[index] = true;
        }
    }

    private void EnqueueNeighbours(int[] board, int index, Queue<int> queue, bool[] queued)
    {
        foreach (var offset in _offsets)
        {
            Enqueue(board, index + offset, queue, queued);
        }
    }
}