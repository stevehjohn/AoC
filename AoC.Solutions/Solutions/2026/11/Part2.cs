using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._11;

[UsedImplicitly]
public class Part2 : Base
{
    public override string GetAnswer()
    {
        var ranges = new List<(long Low, long High)> { (2026, 2026) };

        for (var i = Input.Length - 1; i >= 0; i--)
        {
            ranges = Reverse(ranges, Input[i]);
        }

        return ranges.Sum(r => r.High - r.Low + 1).ToString();
    }

    private static List<(long Low, long High)> Reverse(List<(long Low, long High)> ranges, string line)
    {
        var parts = line[6..].Split(' ');

        var isAdd = parts[0] == "acc";

        var x = long.Parse(isAdd ? parts[2] : parts[0]);

        var mapped = new List<(long Low, long High)>(ranges.Count);

        foreach (var (low, high) in ranges)
        {
            mapped.Add(isAdd ? (low - x, high - x) : (x - high, x - low));
        }

        if (parts.Length == 3)
        {
            return Normalise(mapped);
        }

        var y = long.Parse(parts[6]);

        var isLess = parts[5][0] == '<';

        var result = new List<(long Low, long High)>();

        foreach (var (low, high) in mapped)
        {
            var (l, h) = isLess ? (low, Math.Min(high, y - 1)) : (Math.Max(low, y + 1), high);

            if (l <= h)
            {
                result.Add((l, h));
            }
        }

        foreach (var (low, high) in ranges)
        {
            var (l, h) = isLess ? (Math.Max(low, y), high) : (low, Math.Min(high, y));

            if (l <= h)
            {
                result.Add((l, h));
            }
        }

        return Normalise(result);
    }

    private static List<(long Low, long High)> Normalise(List<(long Low, long High)> ranges)
    {
        ranges.Sort();

        var merged = new List<(long Low, long High)>();

        foreach (var range in ranges)
        {
            if (merged.Count > 0 && range.Low <= merged[^1].High + 1)
            {
                merged[^1] = (merged[^1].Low, Math.Max(merged[^1].High, range.High));
            }
            else
            {
                merged.Add(range);
            }
        }

        return merged;
    }
}