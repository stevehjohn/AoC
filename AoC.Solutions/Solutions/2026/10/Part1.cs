using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._10;

[UsedImplicitly]
public class Part1 : Base
{
    public override string GetAnswer()
    {
        var input = Input.AsSpan();
        
        var startIndex = 0;
        
        var result = 1L;

        for (var endIndex = 0; endIndex <= input.Length; endIndex++)
        {
            if (endIndex == input.Length || string.IsNullOrWhiteSpace(input[endIndex]))
            {
                if (endIndex > startIndex)
                {
                    result *= ProcessRegion(input[startIndex..endIndex]);
                }

                startIndex = endIndex + 1;
            }
        }

        return result.ToString();
    }

    private static long ProcessRegion(ReadOnlySpan<string> region)
    {
        return 0;
    }
}