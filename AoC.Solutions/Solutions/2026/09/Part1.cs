using System.Numerics;
using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._09;

[UsedImplicitly]
public class Part1 : Base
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

        var queued = new bool[cells.Length];

        var queue = new Queue<int>();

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

                if (cells[index] == All)
                {
                    queue.Enqueue(index);

                    queued[index] = true;
                }
            }
        }

        while (queue.TryDequeue(out var index))
        {
            queued[index] = false;

            var previous = cells[index];

            var candidates = previous;

            for (var d = 0; d < 4; d++)
            {
                var neighbour = cells[index + offsets[d]];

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

            if (candidates == previous)
            {
                continue;
            }

            cells[index] = candidates;

            for (var d = 0; d < 4; d++)
            {
                var next = index + offsets[d];

                if (BitOperations.PopCount((uint) cells[next]) > 1 && ! queued[next])
                {
                    queue.Enqueue(next);

                    queued[next] = true;
                }
            }
        }

        var total = 0L;

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var mask = cells[(y + 1) * stride + x + 1];

                if (BitOperations.IsPow2(mask))
                {
                    var cost = Costs[BitOperations.TrailingZeroCount(mask)];

                    total += cost * (1L + y + 1000L * x);
                }
            }
        }

        return total.ToString();
    }
}