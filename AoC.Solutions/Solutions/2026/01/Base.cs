using System.Runtime.InteropServices;
using AoC.Solutions.Extensions;
using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2026._01;

public abstract class Base : Solution
{
    public override string Description => "Dusty Shed";

    private int[] _data;

    protected string Solve(bool mostCommon)
    {
        ParseInput();

        var counts = new Dictionary<int, int>();

        foreach (var id in _data)
        {
            CollectionsMarshal.GetValueRefOrAddDefault(counts, id, out _)++;
        }
        
        var first = (Id: 0, Score: int.MinValue);

        var second = first;

        var third = first;

        foreach (var (id, count) in counts)
        {
            var score = mostCommon ? count : -count;

            if (score > first.Score)
            {
                third = second;

                second = first;

                first = (id, score);
            }
            else if (score > second.Score)
            {
                third = second;

                second = (id, score);
            }
            else if (score > third.Score)
            {
                third = (id, score);
            }
        }

        return ((long) first.Id * second.Id * third.Id).ToString();
    }

    private void ParseInput()
    {
        _data = new int[Input.Length];

        for (var i = 0; i < Input.Length; i++)
        {
            _data[i] = int.FastParse(Input[i]);
        }
    }
}