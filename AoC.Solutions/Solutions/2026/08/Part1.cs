using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._08;

[UsedImplicitly]
public class Part1 : Base
{
    public override string GetAnswer()
    {
        var seed = Input[0].Split(": ")[1];

        var start = int.Parse(Input[1].Split(": ")[1]) - 1;

        var length = int.Parse(Input[2].Split(": ")[1]);

        var chars = seed.ToList();

        for (var n = 1; chars.Count < start + length; n++)
        {
            for (var i = 2 * n - 2; i >= n - 1; i--)
            {
                chars.Add(chars[i]);
            }
        }

        return new string(chars.GetRange(start, length).ToArray());
    }
}