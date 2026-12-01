using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2026._01;

public abstract class Base : Solution
{
    public override string Description => "Dusty Shed";

    protected int[] _data;
    
    protected void ParseInput()
    {
        _data = new int[Input.Length];

        var i = 0;

        foreach (var line in Input)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            _data[i++] = int.Parse(line);
        }

        if (i != _data.Length)
        {
            Array.Resize(ref _data, i);
        }
    }
}