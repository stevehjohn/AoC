using System.Numerics;
using System.Runtime.InteropServices;
using AoC.Solutions.Exceptions;
using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._10;

[UsedImplicitly]
public class Part2 : Base
{
    private int[] _distanceMap;
    
    private int _bits;
    
    private int _mask;
    
    private int _robotCount;

    private readonly PriorityQueue<(UInt128 State, int Steps), int> _queue = new();

    private readonly Dictionary<UInt128, int> _visited = new();

    protected override long ProcessRegion(ReadOnlySpan<string> region)
    {
        _distanceMap = BuildDistanceMap(region);

        var positions = FindRobots(region);

        _robotCount = positions.Length;
        
        _bits = BitOperations.Log2((uint)(_distanceMap.Length - 1)) + 1;
        
        _mask = (int)((1U << _bits) - 1);

        if (_bits * _robotCount > 128)
        {
            throw new PuzzleException("State too large");
        }

        _queue.Clear();
        
        _visited.Clear();

        UInt128 state = 0;
        
        var cost = 0;

        for (var i = 0; i < positions.Length; i++)
        {
            state |= (UInt128)(uint)positions[i] << (i * _bits);

            cost = Math.Max(cost, _distanceMap[positions[i]]);
        }

        _visited[state] = 0;

        _queue.Enqueue((state, 0), cost);

        while (_queue.TryDequeue(out var item, out var priority))
        {
            if (priority == item.Steps)
            {
                return item.Steps;
            }

            if (_visited[item.State] < item.Steps)
            {
                continue;
            }

            AddMovesToQueue(item.State, item.Steps);
        }

        throw new PuzzleException("No solution");
    }

    private void AddMovesToQueue(UInt128 state, int steps)
    {
        steps++;

        foreach (var direction in Directions)
        {
            var offset = direction.X + direction.Y * Width;
            
            var cost = 0;

            UInt128 newState = 0;

            var remaining = state;

            for (var i = 0; i < _robotCount; i++)
            {
                var position = (int)(remaining & (uint)_mask);

                remaining >>= _bits;

                var newPosition = position + offset;

                if (_distanceMap[newPosition] == -1)
                {
                    newPosition = position;
                }

                newState |= (UInt128)(uint)newPosition << (i * _bits);

                cost = Math.Max(cost, _distanceMap[newPosition]);
            }

            ref var previous = ref CollectionsMarshal.GetValueRefOrAddDefault(_visited, newState, out var exists);

            if (exists && previous <= steps)
            {
                continue;
            }

            previous = steps;

            _queue.Enqueue((newState, steps), steps + cost);
        }
    }
}