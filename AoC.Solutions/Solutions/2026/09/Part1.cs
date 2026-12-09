using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._09;

[UsedImplicitly]
public class Part1 : Base
{
    public override string GetAnswer()
    {
        var board = Initialise();

        var (queue, queued) = InitialiseQueue(board);

        if (! PropagateLocal(board, queue, queued))
        {
            throw new InvalidOperationException("No solution");
        }

        return CalculateCost(board).ToString();
    }
}