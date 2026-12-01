using AoC.Solutions.Extensions;
using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2026._01;

public abstract class Base : Solution
{
    public override string Description => "Dusty Shed";

    private int[] _data;

    protected void ParseInput()
    {
        _data = new int[Input.Length];

        for (var i = 0; i < Input.Length; i++)
        {
            _data[i] = int.FastParse(Input[i]);
        }
    }

    protected string Solve(bool mostCommon)
    {
        ParseInput();

        var counts = new Dictionary<int, int>();

        foreach (var id in _data)
        {
            counts.TryGetValue(id, out var count);

            counts[id] = count + 1;
        }

        var entries = new KeyValuePair<int, int>[counts.Count];

        ((ICollection<KeyValuePair<int, int>>) counts).CopyTo(entries, 0);

        Array.Sort(entries, (a, b) => mostCommon
            ? b.Value.CompareTo(a.Value)
            : a.Value.CompareTo(b.Value));

        return ((long) entries[0].Key * entries[1].Key * entries[2].Key).ToString();
    }
}