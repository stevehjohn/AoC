using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._11;

[UsedImplicitly]
public class Part1 : Base
{
    public override string GetAnswer()
    {
        var accumulator = 2026L;

        foreach (var line in Input)
        {
            ProcessInstruction(ref accumulator, line);
        }

        return accumulator.ToString();
    }

    private static void ProcessInstruction(ref long accumulator, string line)
    {
        var parts = line[6..].Split(' ');

        if (parts.Length > 3)
        {
            var operand = long.Parse(parts[6]);
                
            switch (parts[5][0])
            {
                case '<':
                    if (accumulator >= operand)
                    {
                        return;
                    }

                    break;
                
                case '>':
                    if (accumulator <= operand)
                    {
                        return;
                    }

                    break;
            }
        }

        accumulator = parts[0] == "acc"
            ? accumulator + long.Parse(parts[2])
            : long.Parse(parts[0]) - accumulator;
    }
}