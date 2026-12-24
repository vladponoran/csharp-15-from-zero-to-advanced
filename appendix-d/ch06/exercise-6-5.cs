// Exercise 6.5 (solution): a URL slug from a Romanian title
using System.Globalization;
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

string title = "Știri: Ţara, în 2026!";
Console.WriteLine($"{title} -> {Slugify(title)}");
Console.WriteLine($"{"  --C# 15 și .NET 11--  "} -> {Slugify("  --C# 15 și .NET 11--  ")}");

static string Slugify(string text)
{
    // 1. Fix the cedilla letters, then remove all diacritics.
    text = text.Replace('ş', 'ș').Replace('Ş', 'Ș').Replace('ţ', 'ț').Replace('Ţ', 'Ț');
    string decomposed = text.Normalize(NormalizationForm.FormD);

    // 2. Keep letters and digits in lower case; turn every other run into one dash.
    StringBuilder slug = new();
    bool pendingDash = false;
    foreach (char c in decomposed)
    {
        if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
        {
            continue;
        }
        if (char.IsLetterOrDigit(c))
        {
            if (pendingDash && slug.Length > 0)
            {
                slug.Append('-');
            }
            pendingDash = false;
            slug.Append(char.ToLowerInvariant(c));
        }
        else
        {
            pendingDash = true;
        }
    }
    return slug.ToString();
}
