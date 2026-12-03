using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._03;

[UsedImplicitly]
public class Part1 : Base
{
    public override string GetAnswer()
    {
        var height = Input.Length;
        
        var width = Input[0].Length;

        var count = 0;

        for (var y = 0; y < height - 1; y++)
        {
            for (var x = 0; x < width - 1; x++)
            {
                if (Input[y][x] != '#')
                {
                    continue;
                }

                var limit = Math.Min(width - x, height - y);

                for (var d = 1; d < limit; d++)
                {
                    if (Input[y][x + d] == '#' && Input[y + d][x] == '#' && Input[y + d][x + d] == '#')
                    {
                        count++;
                    }
                }
            }
        }

        return count.ToString();
    }
}