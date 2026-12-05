using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._05;

[UsedImplicitly]
public class Part1 : Base
{
    public override string GetAnswer()
    {
        return Solve(3, long.MaxValue).ToString();
    }
}