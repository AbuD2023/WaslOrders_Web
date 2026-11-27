using System.Text;
using System.Text.RegularExpressions;

namespace WaslOrders.Application.Common;

/// <summary>
/// Normalizes Arabic text (hamza variants, taa marbuta, alif maqsura, diacritics) for accurate search.
/// </summary>
public static partial class ArabicTextNormalizer
{
    public static string Normalize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var cleaned = DiacriticsRegex().Replace(input.Trim().ToLowerInvariant(), string.Empty);
        var builder = new StringBuilder(cleaned.Length);

        foreach (var ch in cleaned)
        {
            builder.Append(ch switch
            {
                'أ' or 'إ' or 'آ' => 'ا',
                'ة' => 'ه',
                'ى' => 'ي',
                _ => ch
            });
        }

        return builder.ToString();
    }

    [GeneratedRegex(@"[\u064B-\u065F\u0670]", RegexOptions.Compiled)]
    private static partial Regex DiacriticsRegex();
}
