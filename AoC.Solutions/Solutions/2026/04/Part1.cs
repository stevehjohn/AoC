using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._04;

[UsedImplicitly]
public class Part1 : Base
{
    public override string GetAnswer()
    {
        var answer = Input.Sum(MinInstructions);
        
        return answer.ToString();
    }

    private static int MinInstructions(string barcode)
    {
        Span<char> slots = stackalloc char[barcode.Length];

        for (var k = 1; k <= barcode.Length; k++)
        {
            slots[..k].Clear();

            var valid = true;

            for (var i = 0; i < barcode.Length; i++)
            {
                var c = barcode[i];

                if (c == '?')
                {
                    continue;
                }

                ref var slot = ref slots[i % k];

                if (slot != '\0' && slot != c)
                {
                    valid = false;
                    
                    break;
                }

                slot = c;
            }

            if (valid)
            {
                return k;
            }
        }

        return barcode.Length;
    }
}