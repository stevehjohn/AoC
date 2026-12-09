using System.Numerics;
using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._09;

[UsedImplicitly]
public class Part2 : Base
{
    public override string GetAnswer()
    {
        var board = Initialise();

        var solution = Solve(board) ?? throw new InvalidOperationException("No solution");

        return CalculateCost(solution).ToString();
    }

    private int[] Solve(int[] board)
    {
        if (! Propagate(board))
        {
            return null;
        }

        var best = -1;

        var minimum = 7;

        foreach (var index in Active)
        {
            var count = BitOperations.PopCount((uint) board[index]);

            if (count > 1 && count < minimum)
            {
                best = index;

                minimum = count;

                if (count == 2)
                {
                    break;
                }
            }
        }

        if (best == -1)
        {
            return board;
        }

        var candidates = board[best];

        while (candidates != 0)
        {
            var candidate = candidates & -candidates;

            candidates ^= candidate;

            var copy = (int[]) board.Clone();

            copy[best] = candidate;

            var result = Solve(copy);

            if (result != null)
            {
                return result;
            }
        }

        return null;
    }

    private bool Propagate(int[] board)
    {
        var (queue, queued) = InitialiseQueue(board);

        var parent = new int[board.Length];

        var size = new int[board.Length];

        while (true)
        {
            if (! PropagateLocal(board, queue, queued))
            {
                return false;
            }

            foreach (var index in Active)
            {
                parent[index] = index;

                size[index] = 1;
            }

            foreach (var index in Active)
            {
                for (var d = 1; d <= 2; d++)
                {
                    if ((board[index] & ~Connections[d]) != 0)
                    {
                        continue;
                    }

                    var next = index + Offsets[d];

                    var a = Find(parent, index);

                    var b = Find(parent, next);

                    if (a == b)
                    {
                        if (size[a] != Active.Count)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        if (size[a] < size[b])
                        {
                            (a, b) = (b, a);
                        }

                        parent[b] = a;

                        size[a] += size[b];
                    }
                }
            }

            foreach (var index in Active)
            {
                for (var d = 1; d <= 2; d++)
                {
                    var connection = Connections[d];

                    var candidates = board[index];

                    if ((candidates & connection) == 0 || (candidates & ~connection) == 0)
                    {
                        continue;
                    }

                    var next = index + Offsets[d];

                    var root = Find(parent, index);

                    if (root != Find(parent, next) || size[root] == Active.Count)
                    {
                        continue;
                    }

                    board[index] &= ~connection;

                    board[next] &= ~Connections[d ^ 2];

                    if (board[index] == 0 || board[next] == 0)
                    {
                        return false;
                    }

                    Enqueue(board, index, queue, queued);

                    Enqueue(board, next, queue, queued);

                    EnqueueNeighbours(board, index, queue, queued);

                    EnqueueNeighbours(board, next, queue, queued);
                }
            }

            if (queue.Count == 0)
            {
                return true;
            }
        }
    }

    private static int Find(int[] parent, int index)
    {
        while (parent[index] != index)
        {
            parent[index] = parent[parent[index]];

            index = parent[index];
        }

        return index;
    }
}