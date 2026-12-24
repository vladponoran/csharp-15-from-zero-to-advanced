// Exercise 23.1: a text toolkit as one extension block
string[] samples = ["Never odd or even", "extension", "  A man, a plan, a canal: Panama  ", ""];
foreach (string sample in samples)
{
    Console.WriteLine($"[{sample.Center(36)}] palindrome: {sample.IsPalindrome,-5} vowels: {sample.VowelCount}");
}
Console.WriteLine(string.Banner("Chapter 23", '='));
Console.WriteLine("ab".Repeat(3));
Console.WriteLine($"[{"".Repeat(5)}]");

static class TextToolkit
{
    extension(string text)
    {
        // Letters only, compared without regard to case
        public bool IsPalindrome
        {
            get
            {
                int left = 0, right = text.Length - 1;
                while (left < right)
                {
                    if (!char.IsLetter(text[left])) { left++; continue; }
                    if (!char.IsLetter(text[right])) { right--; continue; }
                    if (char.ToLowerInvariant(text[left]) != char.ToLowerInvariant(text[right])) return false;
                    left++;
                    right--;
                }
                return true;
            }
        }

        public int VowelCount
        {
            get
            {
                int count = 0;
                foreach (char c in text)
                {
                    if ("aeiouAEIOU".Contains(c)) count++;
                }
                return count;
            }
        }

        public string Repeat(int times)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(times);
            string result = "";
            for (int i = 0; i < times; i++) result += text;
            return result;
        }

        // Pads on both sides; a text longer than width is returned unchanged
        public string Center(int width)
        {
            string trimmed = text.Trim();
            if (trimmed.Length >= width) return trimmed;
            int left = (width - trimmed.Length) / 2;
            return trimmed.PadLeft(trimmed.Length + left).PadRight(width);
        }
    }

    extension(string)
    {
        public static string Banner(string title, char line)
        {
            string rule = new string(line, title.Length + 4);
            return $"{rule}\n  {title}\n{rule}";
        }
    }
}
