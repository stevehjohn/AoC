using AoC.Solutions.Extensions;
using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2026._06;

public abstract class Base : Solution
{
    public override string Description => "Obscured Airfield";

    protected List<Light> Lights = [];
    
    protected void ParseInput()
    {
        foreach (var line in Input)
        {
            var parts = line.Split('-');

            var id = int.FastParse(parts[0]);

            var connections = parts[1].Split(',').Select(int.FastParse).ToList();
            
            Lights.Add(new Light(id, connections));
        }
    }
}