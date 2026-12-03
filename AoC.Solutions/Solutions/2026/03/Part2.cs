namespace AoC.Solutions.Solutions._2026._03;

public class Part2 : Base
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

                for (var dx = 1; x + dx < width; dx++)
                {
                    var limit = Math.Min(x, height - y - dx - 1);

                    for (var dy = 0; dy <= limit; dy++)
                    {
                        if (Input[y + dy][x + dx] == '#' && Input[y + dx][x - dy] == '#' && Input[y + dx + dy][x + dx - dy] == '#')
                        {
                            count++;
                        }
                    }
                }
            }
        }

        return count.ToString();
    }}