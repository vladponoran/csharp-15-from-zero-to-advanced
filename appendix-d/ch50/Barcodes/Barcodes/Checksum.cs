namespace Barcodes;

// How it is calculated concerns nobody outside.
internal static class Checksum
{
    internal static char DigitFor(ReadOnlySpan<char> digits)
    {
        int sum = 0;
        for (int i = 0; i < digits.Length; i++)
        {
            sum += (digits[i] - '0') * (i % 2 == 0 ? 1 : 3);
        }
        return (char)('0' + (10 - sum % 10) % 10);
    }
}
