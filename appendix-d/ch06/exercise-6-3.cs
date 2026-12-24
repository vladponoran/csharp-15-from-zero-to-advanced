// Exercise 6.3 (solution): palindromes
using System.Text;

Console.WriteLine($"Ene purta patru pene: {IsPalindrome("Ene purta patru pene")}");
Console.WriteLine($"A man, a plan, a canal: Panama: {IsPalindrome("A man, a plan, a canal: Panama")}");
Console.WriteLine($"C# 15: {IsPalindrome("C# 15")}");

static bool IsPalindrome(string text)
{
    StringBuilder cleaned = new();
    foreach (char c in text)
    {
        if (char.IsLetterOrDigit(c))
        {
            cleaned.Append(char.ToLowerInvariant(c));
        }
    }

    string s = cleaned.ToString();
    for (int i = 0, j = s.Length - 1; i < j; i++, j--)
    {
        if (s[i] != s[j])
        {
            return false;
        }
    }
    return true;
}
