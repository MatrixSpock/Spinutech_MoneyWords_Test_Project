using System.Globalization;

namespace MoneyWords.Core;

public sealed class AmountToWordsConverter : IAmountToWordsConverter
{
    private static readonly string[] Ones =
    {
        "zero","one","two","three","four","five","six","seven","eight","nine",
        "ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"
    };

    private static readonly string[] Tens =
    {
        "", "", "twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"
    };

    public string Convert(decimal amount)
    {
        var normalized = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        bool isNegative = normalized < 0;
        normalized = Math.Abs(normalized);

        long dollars = (long)Math.Truncate(normalized);
        int cents = (int)((normalized - dollars) * 100m);

        if (cents == 100) { dollars += 1; cents = 0; }

        string words = WordsForWholeNumber(dollars);
        string result = $"{words} and {cents:00}/100 dollars";
        if (isNegative) result = "Negative " + result;

        return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(result.ToLowerInvariant());
    }

    private static string WordsForWholeNumber(long n)
    {
        if (n == 0) return "zero";

        return string.Join(" ", new[]
        {
            Chunk(n, 1_000_000_000, "billion"),
            Chunk(n % 1_000_000_000, 1_000_000, "million"),
            Chunk(n % 1_000_000, 1_000, "thousand"),
            UnderThousand(n % 1_000)
        }.Where(s => !string.IsNullOrWhiteSpace(s))).Trim();
    }

    private static string Chunk(long n, long divisor, string scale)
    {
        long count = n / divisor;
        if (count == 0) return "";
        return $"{UnderThousand(count)} {scale}";
    }

    private static string UnderThousand(long n)
    {
        if (n == 0) return "";

        var parts = new List<string>();
        long hundreds = n / 100;
        long remainder = n % 100;

        if (hundreds > 0) parts.Add($"{Ones[hundreds]} hundred");

        if (remainder > 0)
        {
            if (remainder < 20) parts.Add(Ones[remainder]);
            else
            {
                long t = remainder / 10;
                long o = remainder % 10;
                string tens = Tens[t];
                parts.Add(o > 0 ? $"{tens}-{Ones[o]}" : tens);
            }
        }

        return string.Join(" ", parts);
    }
}
