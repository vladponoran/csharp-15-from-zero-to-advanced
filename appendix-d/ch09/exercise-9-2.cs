// Exercise 9.2 (solution): parsing and simplifying a fraction
foreach (string text in (string[])["6/8", "-10/4", "7/1", "3/0", "1/2/3", "a/b"])
{
    if (TryParseFraction(text, out int numerator, out int denominator))
    {
        Simplify(ref numerator, ref denominator);
        Console.WriteLine($"{text,-6} -> {numerator}/{denominator}");
    }
    else
    {
        Console.WriteLine($"{text,-6} -> invalid");
    }
}

static bool TryParseFraction(string text, out int numerator, out int denominator)
{
    numerator = 0;
    denominator = 1;
    int slash = text.IndexOf('/');
    if (slash < 0 || slash != text.LastIndexOf('/'))
    {
        return false;
    }
    return int.TryParse(text.Substring(0, slash), out numerator)
        && int.TryParse(text.Substring(slash + 1), out denominator)
        && denominator != 0;
}

static void Simplify(ref int numerator, ref int denominator)
{
    int divisor = Gcd(Math.Abs(numerator), Math.Abs(denominator));
    numerator /= divisor;
    denominator /= divisor;
}

static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);
