namespace Lectern;

// The number below the barcode, 13 digits. An ISBN is one of them, and every board game has one, too.
// There is only one way to get an Ean, so whoever has one knows that its check digit is right.
public sealed record Ean
{
    private Ean(string digits) => Digits = digits;

    public string Digits { get; }

    public static Result<Ean> Parse(string text)
    {
        string digits = text.Replace("-", "").Replace(" ", "");
        if (digits.Length != 13 || !digits.All(char.IsAsciiDigit))
        {
            return new Problem($"'{text}' does not have 13 digits");
        }
        int sum = digits.Select((c, i) => (c - '0') * (i % 2 == 0 ? 1 : 3)).Sum();
        return sum % 10 == 0 ? new Ean(digits) : new Problem($"{text} has a wrong digit");
    }

    public override string ToString() => Digits;
}
