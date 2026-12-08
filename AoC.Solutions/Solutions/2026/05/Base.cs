using AoC.Solutions.Extensions;
using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2026._05;

public abstract class Base : Solution
{
    public override string Description => "Rhythmic Factory";

    protected long Solve(int maxPresses, long maxValue)
    {
        var buttons = string.Join(" ", Input)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(ParseButton)
            .ToArray();

        var visited = new HashSet<long> { 0 };

        var queue = new Queue<(long Value, int Presses)>();

        queue.Enqueue((0, 0));

        long sum = 0;

        while (queue.TryDequeue(out var state))
        {
            if (state.Presses == maxPresses)
            {
                continue;
            }

            foreach (var button in buttons)
            {
                var value = button(state.Value);

                if (value > maxValue || !visited.Add(value))
                {
                    continue;
                }

                sum += value;

                queue.Enqueue((value, state.Presses + 1));
            }
        }

        return sum;
    }

    private static Func<long, long> ParseButton(string button)
    {
        button = button[1..^1];

        switch (button)
        {
            case "oct":
                return ConvertOctal;

            case "bksp":
                return n => n / 10;
        }

        if (button.Contains("->"))
        {
            var parts = button.Split("->");

            return n => long.FastParse(n.ToString().Replace(parts[0], parts[1]));
        }

        switch (button[0])
        {
            case '*':
            {
                var multiplier = long.FastParse(button[1..]);

                return n => n * multiplier;
            }
            case '/':
            {
                var divisor = long.FastParse(button[1..]);

                return n => n / divisor;
            }
        }

        var number = long.FastParse(button);

        long scale = 10;

        for (var i = 1; i < button.Length; i++)
        {
            scale *= 10;
        }

        return n => n * scale + number;
    }

    private static long ConvertOctal(long value)
    {
        long result = 0;
        
        long scale = 1;

        while (value > 0)
        {
            result += (value & 7) * scale;

            value >>= 3;

            scale *= 10;
        }

        return result;
    }
}