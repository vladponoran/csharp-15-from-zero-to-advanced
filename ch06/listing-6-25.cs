// Listing 6.25: normalization, diacritics and the Romanian ș
using System.Globalization;
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

string composed = "café";
string decomposed = "cafe\u0301";
Console.WriteLine($"{composed} vs {decomposed}: lengths {composed.Length} and {decomposed.Length}");
Console.WriteLine($"== : {composed == decomposed}");
Console.WriteLine($"after Normalize(): {composed.Normalize() == decomposed.Normalize()}");
Console.WriteLine($"culture-aware Equals: {string.Equals(composed, decomposed, StringComparison.InvariantCulture)}");

string commaBelow = "ș";   // U+0219, the correct Romanian letter
string cedilla = "ş";      // U+015F, the Turkish letter often used instead
Console.WriteLine($"U+{(int)commaBelow[0]:X4} vs U+{(int)cedilla[0]:X4}, equal: {commaBelow == cedilla}");

string fancy = "ﬁle x² ①½ Ｃ＃";
Console.WriteLine($"{fancy} -> FormC: {fancy.Normalize(NormalizationForm.FormC)} (length {fancy.Normalize().Length})");
Console.WriteLine($"{fancy} -> FormKC: {fancy.Normalize(NormalizationForm.FormKC)} (length {fancy.Normalize(NormalizationForm.FormKC).Length})");
Console.WriteLine($"é in FormKD: {"é".Normalize(NormalizationForm.FormKD).Length} chars, IsNormalized(FormC): {"cafe\u0301".IsNormalized()}");

Console.WriteLine(RemoveDiacritics("Știință și tehnică în București"));
Console.WriteLine(FixRomanian("Ştiinţă şi tehnică"));

static string RemoveDiacritics(string text)
{
    string decomposedText = text.Normalize(NormalizationForm.FormD);
    StringBuilder result = new(decomposedText.Length);
    foreach (char c in decomposedText)
    {
        if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
        {
            result.Append(c);
        }
    }
    return result.ToString().Normalize(NormalizationForm.FormC);
}

static string FixRomanian(string text) =>
    text.Replace('ş', 'ș').Replace('Ş', 'Ș').Replace('ţ', 'ț').Replace('Ţ', 'Ț');
