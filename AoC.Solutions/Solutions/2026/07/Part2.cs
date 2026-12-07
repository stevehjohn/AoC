using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._07;

[UsedImplicitly]
public class Part2 : Base
{
    public override string GetAnswer()
    {
        return SolveLinear();
    }

    private string SolveLinear()
    {
        var ids = new Dictionary<string, int>();
        
        var equations = new List<(Dictionary<int, double> Terms, double X, double Y)>();

        foreach (var line in Input)
        {
            var parts = line.Split(' ');
            
            var terms = new Dictionary<int, double>();

            AddTerm(parts[0], 1);

            double x = 0;
            
            double y = 0;

            switch (parts[2])
            {
                case "at":
                    (x, y) = Parse(parts[3]);
                    
                    break;

                case "between":
                    AddTerm(parts[0], 1);
                    
                    AddTerm(parts[3], -1);
                    
                    AddTerm(parts[5], -1);
                    
                    break;

                default:
                    (x, y) = Parse(parts[2]);
                    
                    AddTerm(parts[4], -1);
                    
                    break;
            }

            equations.Add((terms, x, y));

            void AddTerm(string name, double coefficient)
            {
                if (! ids.TryGetValue(name, out var id))
                {
                    id = ids.Count;
                    
                    ids.Add(name, id);
                }

                terms[id] = terms.GetValueOrDefault(id) + coefficient;
            }
        }

        var n = ids.Count;
        
        var m = equations.Count;
        
        var matrix = new double[m][];

        for (var i = 0; i < m; i++)
        {
            var (terms, x, y) = equations[i];
            
            var row = new double[n + 2];

            foreach (var (id, coefficient) in terms)
            {
                row[id] = coefficient;
            }

            row[n] = x;
            
            row[n + 1] = y;

            matrix[i] = row;
        }

        const double epsilon = 1e-9;

        var pivots = new List<int>();
        
        var rank = 0;

        for (var col = 0; col < n && rank < m; col++)
        {
            var pivot = rank;

            for (var r = rank + 1; r < m; r++)
            {
                if (Math.Abs(matrix[r][col]) > Math.Abs(matrix[pivot][col]))
                {
                    pivot = r;
                }
            }

            if (Math.Abs(matrix[pivot][col]) < epsilon)
            {
                continue;
            }

            (matrix[rank], matrix[pivot]) = (matrix[pivot], matrix[rank]);

            var source = matrix[rank];
            
            var divisor = source[col];

            for (var c = col; c < n + 2; c++)
            {
                source[c] /= divisor;
            }

            for (var r = rank + 1; r < m; r++)
            {
                var target = matrix[r];
                
                var factor = target[col];

                if (Math.Abs(factor) < epsilon)
                {
                    continue;
                }

                target[col] = 0;

                for (var c = col + 1; c < n + 2; c++)
                {
                    target[c] -= factor * source[c];
                }
            }

            pivots.Add(col);
            
            rank++;
        }

        var query = new double[n];

        query[ids["X"]] = 1;

        double resultX = 0;
        
        double resultY = 0;

        for (var r = 0; r < rank; r++)
        {
            var col = pivots[r];
            
            var factor = query[col];

            if (Math.Abs(factor) < epsilon)
            {
                continue;
            }

            var row = matrix[r];

            query[col] = 0;

            for (var c = col + 1; c < n; c++)
            {
                query[c] -= factor * row[c];
            }

            resultX += factor * row[n];
            
            resultY += factor * row[n + 1];
        }

        if (query.Any(v => Math.Abs(v) > epsilon))
        {
            throw new InvalidOperationException("X is not uniquely determined.");
        }

        return $"{Math.Round(resultX)},{Math.Round(resultY)}";

        static (double X, double Y) Parse(string value)
        {
            var span = value.AsSpan();
            
            var comma = span.IndexOf(',');

            return (long.Parse(span[..comma]), long.Parse(span[(comma + 1)..]));
        }
    }
}