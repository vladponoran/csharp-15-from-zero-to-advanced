namespace Barcodes;

// The number under a barcode: 13 digits, the last one is calculated from the others.
public static class Ean
{
    public static bool IsValid(string? code) =>
        code is { Length: 13 } && code.All(char.IsAsciiDigit) && Checksum.DigitFor(code.AsSpan(0, 12)) == code[12];

    public static string Complete(string twelveDigits)
    {
        if (twelveDigits.Length != 12 || !twelveDigits.All(char.IsAsciiDigit))
        {
            throw new ArgumentException("twelve digits are needed", nameof(twelveDigits));
        }
        return twelveDigits + Checksum.DigitFor(twelveDigits);
    }
}
