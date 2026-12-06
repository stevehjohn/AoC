using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._06;

[UsedImplicitly]
public class Part1 : Base
{
    public override string GetAnswer()
    {
        ParseInput();

        while (Lights.Count > 1)
        {
            var perimeter = Lights.Values
                .Where(l => l.Connections.Count < 4)
                .ToArray();

            foreach (var light in perimeter)
            {
                foreach (var connection in light.Connections)
                {
                    Lights[connection].Connections.Remove(light.Id);
                }
            }

            foreach (var light in perimeter)
            {
                Lights.Remove(light.Id);
            }
        }

        return Lights.Keys.Single().ToString();
    }
}