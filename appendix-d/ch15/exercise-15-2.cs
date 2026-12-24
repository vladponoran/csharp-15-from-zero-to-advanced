// Exercise 15.2: a static class of text helpers
string[] samples = ["Level", "Never odd or even", "C# is fun", ""];
foreach (string sample in samples)
{
    Console.WriteLine($"\"{sample}\": {TextStats.CountVowels(sample)} vowels, " +
        $"{TextStats.CountWords(sample)} words, palindrome: {TextStats.IsPalindrome(sample)}");
}
Console.WriteLine($"calls: {TextStats.Calls}");

static class TextStats
{
    private const string Vowels = "aeiou";

    public static int Calls { get; private set; }

    public static int CountVowels(string text)
    {
        Calls++;
        int count = 0;
        foreach (char c in text)
        {
            if (Vowels.Contains(char.ToLowerInvariant(c)))
            {
                count++;
            }
        }
        return count;
    }

    public static int CountWords(string text)
    {
        Calls++;
        return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    }

    public static bool IsPalindrome(string text)
    {
        Calls++;
        int left = 0;
        int right = text.Length - 1;
        while (left < right)
        {
            if (!char.IsLetterOrDigit(text[left]))
            {
                left++;
            }
            else if (!char.IsLetterOrDigit(text[right]))
            {
                right--;
            }
            else if (char.ToLowerInvariant(text[left]) != char.ToLowerInvariant(text[right]))
            {
                return false;
            }
            else
            {
                left++;
                right--;
            }
        }
        return true;
    }
}
