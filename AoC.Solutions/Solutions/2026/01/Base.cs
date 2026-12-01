using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2026._01;

public abstract class Base : Solution
{
    public override string Description => "Dusty Shed";

    protected int[] Data;
    
    protected void ParseInput()
    {
        Data = new int[Input.Length];

        var i = 0;

        foreach (var line in Input)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            Data[i++] = int.Parse(line);
        }

        if (i != Data.Length)
        {
            Array.Resize(ref Data, i);
        }
    }
}