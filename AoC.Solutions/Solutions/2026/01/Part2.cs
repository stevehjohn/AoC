using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._01;

[UsedImplicitly]
public class Part2 : Base
{
    public override string GetAnswer()
    {
        ParseInput();

        var counts = new Dictionary<int, int>();

        foreach (var id in Data)
        {
            counts.TryGetValue(id, out var count);

            counts[id] = count + 1;
        }

        var entries = counts.ToArray();

        Array.Sort(entries, (a, b) => a.Value.CompareTo(b.Value));

        return ((long) entries[0].Key * entries[1].Key * entries[2].Key).ToString();
    }
}