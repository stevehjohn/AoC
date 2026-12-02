using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._02;

[UsedImplicitly]
public class Part2 : Base
{
    public override string GetAnswer()
    {
        Span<int> counts = stackalloc int[6];

        counts.Clear();

        foreach (var target in Input[0])
        {
            counts[Waypoints.IndexOf(target)]++;
        }

        var position = 0;

        var steps = counts[0] * 6;

        for (var target = 5; target > 0; target--)
        {
            var count = counts[target];

            if (count == 0)
            {
                continue;
            }

            steps += (target - position + 5) % 6 + 1;

            steps += (count - 1) * 6;

            position = target;
        }

        return steps.ToString();
    }
}