using AoC.Solutions.Extensions;
using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2026._06;

public abstract class Base : Solution
{
    public override string Description => "Obscured airfield";

    protected Dictionary<int, Light> Lights;

    protected void ParseInput()
    {
        Lights = [];

        foreach (var line in Input)
        {
            var parts = line.Split('-');
            
            var id = int.FastParse(parts[0]);

            foreach (var connection in parts[1].Split(','))
            {
                var other = int.FastParse(connection);

                GetLight(id).Connections.Add(other);
                
                GetLight(other).Connections.Add(id);
            }
        }
    }

    private Light GetLight(int id)
    {
        if (!Lights.TryGetValue(id, out var light))
        {
            light = new Light(id, []);
            
            Lights.Add(id, light);
        }

        return light;
    }
}