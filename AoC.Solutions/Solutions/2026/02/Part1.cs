using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._02;

[UsedImplicitly]
public class Part1 : Base
{
    private const string Waypoints = "roygbv";

    public override string GetAnswer()
    {
        var position = 0;

        var steps = 0;

        foreach (var target in Input[0])
        {
            var next = Waypoints.IndexOf(target);

            steps += (next - position + 5) % 6 + 1;

            position = next;
        }

        return steps.ToString();
    }
}