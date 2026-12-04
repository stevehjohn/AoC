using System.Numerics;
using MathNet.Numerics.IntegralTransforms;

using JetBrains.Annotations;

namespace AoC.Solutions.Solutions._2026._04;

[UsedImplicitly]
public class Part2 : Base
{
    public override string GetAnswer()
    {   
        return MinInstructions(string.Concat(Input)).ToString();
    }
    
    private static int MinInstructions(string barcode)
    {
        var n = barcode.Length;

        var size = 1;

        while (size < 2 * n)
        {
            size <<= 1;
        }

        var a = new Complex[size];
        
        var b = new Complex[size];
        
        var c = new Complex[size];

        for (var i = 0; i < n; i++)
        {
            var x = barcode[i] switch
            {
                'r' => 1,
                'o' => 2,
                'y' => 3,
                'g' => 4,
                'b' => 5,
                'v' => 6,
                _ => 0
            };

            a[i] = x;
            b[i] = x * x;
            c[i] = x * x * x;
        }

        const FourierOptions options = FourierOptions.Matlab;

        Fourier.Forward(a, options);
        
        Fourier.Forward(b, options);
        
        Fourier.Forward(c, options);

        for (var i = 0; i < size; i++)
        {
            a[i] = 2 * (Complex.Conjugate(a[i]) * c[i]).Real - 2 * (b[i].Real * b[i].Real + b[i].Imaginary * b[i].Imaginary);        }

        Fourier.Inverse(a, options);

        var conflicts = new bool[n];

        for (var d = 1; d < n; d++)
        {
            conflicts[d] = a[d].Real > 0.5;
        }

        for (var k = 1; k < n; k++)
        {
            var valid = true;

            for (var d = k; d < n; d += k)
            {
                if (conflicts[d])
                {
                    valid = false;
                    
                    break;
                }
            }

            if (valid)
            {
                return k;
            }
        }

        return n;
    }
}