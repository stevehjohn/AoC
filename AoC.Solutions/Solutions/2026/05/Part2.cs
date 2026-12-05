using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._05;

[UsedImplicitly]
public class Part2 : Base
{
    public override string GetAnswer()
    {
        return Solve(int.MaxValue, 9999).ToString();
    }
}