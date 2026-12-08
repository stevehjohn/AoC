namespace AoC.Solutions.Extensions;

public static class LongExtensions
{
    extension(long)
    {
        public static long FastParse(string input)
        {
            return long.FastParse(input.AsSpan());
        }

        public static long FastParse(ReadOnlySpan<char> input)
        {
            if (input.Length == 0)
            {
                throw new FormatException("Input string is empty.");
            }

            var result = 0L;

            var i = 0;

            var negative = false;

            if (input[0] == '-')
            {
                negative = true;

                i = 1;
            }

            if (input[0] == '+')
            {
                i = 1;
            }

            for (; i < input.Length; i++)
            {
                var digit = input[i];

                if (char.IsWhiteSpace(digit) || digit == ',')
                {
                    continue;
                }

                if (digit is < '0' or > '9')
                {
                    break;
                }

                result = negative
                    ? result * 10 - (digit - '0')
                    : result * 10 + (digit - '0');
            }

            if (i == (negative ? 1 : 0))
            {
                throw new FormatException("No integer input.");
            }

            return result;
        }
    }
}