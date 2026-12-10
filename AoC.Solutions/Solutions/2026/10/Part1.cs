using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._10;

[UsedImplicitly]
public class Part1 : Base
{
    protected override long ProcessRegion(ReadOnlySpan<string> region)
    {
        var distances = BuildDistanceMap(region);
        
        var robots = FindRobots(region);

        var result = 0L;

        foreach (var robot in robots)
        {
            result += distances[robot];
        }

        return result;
    }
}
