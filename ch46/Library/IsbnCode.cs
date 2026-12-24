namespace Library;

// The number of a book as a number: 8 bytes, no string. The same rules as in Isbn, applied to a view of a text.
public readonly record struct IsbnCode(long Value) : IComparable<IsbnCode>
{
    // 978 or 979 and ten more digits, with at most one hyphen or space before each of them, and a check digit that is right.
    public static bool TryParse(ReadOnlySpan<char> text, out IsbnCode code)
    {
        code = default;
        text = text.Trim();
        long value = 0;
        int digits = 0, sum = 0;
        bool mayPause = false;                                                // directly after a digit
        foreach (char c in text)
        {
            if (char.IsAsciiDigit(c) && digits < 13)
            {
                int digit = c - '0';
                sum += digits % 2 == 0 ? digit : 3 * digit;
                value = 10 * value + digit;
                digits++;
                mayPause = digits >= 3;                                       // the prefix is not divided
            }
            else if (c is '-' or ' ' && mayPause)
            {
                mayPause = false;
            }
            else
            {
                return false;
            }
        }
        if (digits != 13 || !mayPause || sum % 10 != 0 || value / 10_000_000_000 is not (978 or 979))
        {
            return false;
        }
        code = new(value);
        return true;
    }

    public int CompareTo(IsbnCode other) => Value.CompareTo(other.Value);

    // The key of the catalog: 978-0441013593. The only allocation is the result.
    public override string ToString() => string.Create(14, Value, static (target, value) =>
    {
        for (int i = target.Length - 1; i >= 0; i--)
        {
            if (i == 3)
            {
                target[i] = '-';
                continue;
            }
            target[i] = (char)('0' + value % 10);
            value /= 10;
        }
    });
}
