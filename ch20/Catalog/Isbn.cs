// Isbn.cs: a validated ISBN-13, compared by its digits
readonly record struct Isbn
{
    private Isbn(string digits) => Digits = digits;

    public string Digits { get; }

    public static Isbn Parse(string text)
    {
        string digits = text.Replace("-", "").Replace(" ", "");
        if (digits.Length != 13)
        {
            throw new FormatException($"'{text}' does not have 13 digits.");
        }
        int sum = 0;
        for (int i = 0; i < 13; i++)
        {
            if (digits[i] < '0' || digits[i] > '9')
            {
                throw new FormatException($"'{text}' contains '{digits[i]}'.");
            }
            int digit = digits[i] - '0';
            sum += i % 2 == 0 ? digit : digit * 3;
        }
        if (sum % 10 != 0)
        {
            throw new FormatException($"'{text}' has a wrong check digit.");
        }
        return new Isbn(digits);
    }

    public override string ToString() => Digits;
}
