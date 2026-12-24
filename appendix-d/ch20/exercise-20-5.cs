// Exercise 20.5: money as a readonly record struct
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Money ten = new Money(10m, "EUR");
Console.WriteLine($"{ten} == {new Money(10.00m, "EUR")}: {ten == new Money(10.00m, "EUR")}");
Console.WriteLine($"{ten} + 2.55 EUR = {ten.Add(new Money(2.55m, "EUR"))}");
Console.WriteLine($"{ten} - 0.99 EUR = {ten.Subtract(new Money(0.99m, "EUR"))}");
Console.WriteLine($"{ten} x 0.333 = {ten.Multiply(0.333m)}");

Money hundred = new Money(100m, "EUR");
Money[] parts = hundred.Allocate(3);
Money sum = new Money(0m, "EUR");
foreach (Money part in parts)
{
    Console.Write($"{part}  ");
    sum = sum.Add(part);
}
Console.WriteLine($"sum {sum}, equal to the original: {sum == hundred}");

string[] tests = ["USD + EUR", "eur", "EURO"];
foreach (string test in tests)
{
    try
    {
        Money result = test switch
        {
            "USD + EUR" => new Money(1m, "USD").Add(ten),
            _ => new Money(1m, test),
        };
        Console.WriteLine(result);
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"{test}: {e.Message}");
    }
    catch (ArgumentException e)
    {
        Console.WriteLine($"{test}: {e.Message}");
    }
}

Money a = new Money(5m, "EUR"), b = new Money(5m, "EUR");
bool same = true;
long before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1000; i++)
{
    same &= a == b;
}
Console.WriteLine($"1000 comparisons allocated {GC.GetAllocatedBytesForCurrentThread() - before} bytes ({same})");

readonly record struct Money(decimal Amount, string Currency)
{
    public string Currency { get; init => field = Check(value); } = Check(Currency);

    public Money Add(Money other) => this with { Amount = Amount + Same(other).Amount };

    public Money Subtract(Money other) => this with { Amount = Amount - Same(other).Amount };

    public Money Multiply(decimal factor) => this with { Amount = Math.Round(Amount * factor, 2) };

    public Money[] Allocate(int parts)
    {
        long cents = (long)(Amount * 100);
        long share = cents / parts, extra = cents % parts;
        Money[] result = new Money[parts];
        for (int i = 0; i < parts; i++)
        {
            long these = i < extra ? share + 1 : share;
            result[i] = this with { Amount = these / 100m };
        }
        return result;
    }

    public override string ToString() => $"{Amount:0.00} {Currency}";

    private Money Same(Money other)
    {
        return other.Currency == Currency
            ? other
            : throw new InvalidOperationException($"Cannot combine {Currency} with {other.Currency}.");
    }

    private static string Check(string currency)
    {
        if (currency.Length != 3)
        {
            throw new ArgumentException($"'{currency}' is not a three-letter code.", nameof(Currency));
        }
        foreach (char c in currency)
        {
            if (c < 'A' || c > 'Z')
            {
                throw new ArgumentException($"'{currency}' must be in upper case.", nameof(Currency));
            }
        }
        return currency;
    }
}
