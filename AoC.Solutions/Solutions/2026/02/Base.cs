using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2026._02;

public abstract class Base : Solution
{
    public override string Description => "Fulminating Farmland";

    private const string Waypoints = "roygbv";

    protected string Solve()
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