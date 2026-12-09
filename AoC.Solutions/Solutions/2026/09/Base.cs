using System.Numerics;
using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2026._09;

public abstract class Base : Solution
{
    private const int All = 0b111111;

    private static readonly int[] Costs = [2, 3, 5, 7, 11, 13];

    protected static readonly int[] Connections =
    [
        0b110001,
        0b010110,
        0b001101,
        0b101010
    ];

    protected readonly List<int> Active = [];

    protected int[] Offsets;

    private int _stride;

    public override string Description => "Peaceful parlour";

    protected int[] Initialise()
    {
        var height = Input.Length;

        var width = Input[0].Length;

        _stride = width + 2;

        var cells = new int[_stride * (height + 2)];

        Active.Clear();

        Offsets = [-_stride, 1, _stride, -1];

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var index = (y + 1) * _stride + x + 1;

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
                    Active.Add(index);
                }
            }
        }

        return cells;
    }

    protected long CalculateCost(int[] board)
    {
        var total = 0L;

        foreach (var index in Active)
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

    protected (Queue<int> Queue, bool[] Queued) InitialiseQueue(int[] board)
    {
        var queue = new Queue<int>(Active);

        var queued = new bool[board.Length];

        foreach (var index in Active)
        {
            queued[index] = true;
        }

        return (queue, queued);
    }

    protected bool PropagateLocal(int[] board, Queue<int> queue, bool[] queued)
    {
        while (queue.TryDequeue(out var index))
        {
            queued[index] = false;

            var previous = board[index];

            var candidates = previous;

            for (var d = 0; d < 4; d++)
            {
                var neighbour = board[index + Offsets[d]];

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

    protected static void Enqueue(int[] board, int index, Queue<int> queue, bool[] queued)
    {
        if (board[index] != 0 && ! queued[index])
        {
            queue.Enqueue(index);

            queued[index] = true;
        }
    }

    protected void EnqueueNeighbours(int[] board, int index, Queue<int> queue, bool[] queued)
    {
        foreach (var offset in Offsets)
        {
            Enqueue(board, index + offset, queue, queued);
        }
    }
}