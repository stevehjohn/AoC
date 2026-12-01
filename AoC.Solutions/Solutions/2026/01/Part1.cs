using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._01;

[UsedImplicitly]
public class Part1 : Base
{
    public override string GetAnswer()
    {
        ParseInput();

        var counts = new Dictionary<int, int>();

        var maxCount = 0;

        var maxId = 0;

        foreach (var id in _data)
        {
            counts.TryGetValue(id, out var count);

            counts[id] = ++count;

            if (count > maxCount)
            {
                maxCount = count;

                maxId = id;
            }
        }

        return maxCount.ToString();
    }
}