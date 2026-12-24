// Listing 15.2: static methods: helpers, operations on two objects, and factory methods
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine($"36.6 C = {Temperature.ToFahrenheit(36.6):F1} F");

Money price = Money.FromDecimal(12.50m, "EUR");
Money tax = Money.FromCents(238, "EUR");
Money total = Money.Add(price, tax);                // a static method that sees both objects
Console.WriteLine($"{price.Format()} + {tax.Format()} = {total.Format()}");

Money parsed = Money.Parse("19.99 RON");
Console.WriteLine($"parsed: {parsed.Format()}");

string[] inputs = ["7.5 USD", "seven USD", "3 EURO", "-2 USD"];
foreach (string input in inputs)
{
    if (Money.TryParse(input, out Money? money))
    {
        Console.WriteLine($"TryParse(\"{input}\"): {money.Format()}");
    }
    else
    {
        Console.WriteLine($"TryParse(\"{input}\"): rejected");
    }
}

try
{
    Money.Add(price, parsed);
}
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);
}

class Temperature
{
    public static double ToFahrenheit(double celsius) => celsius * 9 / 5 + 32;
}

class Money
{
    private readonly long cents;                    // the amount, in hundredths
    private readonly string currency;

    private Money(long cents, string currency)      // private: only the factory methods call it
    {
        this.cents = cents;
        this.currency = currency;
    }

    public static Money FromCents(long cents, string currency)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(cents);   // amounts are never negative here
        if (currency.Length != 3)
        {
            throw new ArgumentException($"'{currency}' is not a currency code.", nameof(currency));
        }
        return new Money(cents, currency.ToUpperInvariant());
    }

    public static Money FromDecimal(decimal amount, string currency) =>
        FromCents((long)Math.Round(amount * 100), currency);

    public static Money Parse(string text)
    {
        if (TryParse(text, out Money? money))
        {
            return money;
        }
        throw new FormatException($"'{text}' is not an amount followed by a currency code.");
    }

    public static bool TryParse(string text, [NotNullWhen(true)] out Money? money)
    {
        money = null;
        string[] parts = text.Split(' ');
        if (parts.Length != 2 || parts[1].Length != 3
            || !decimal.TryParse(parts[0], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
        {
            return false;
        }
        if (amount < 0)
        {
            return false;
        }
        money = FromDecimal(amount, parts[1]);
        return true;
    }

    public static Money Add(Money a, Money b)
    {
        if (a.currency != b.currency)                // private fields of two other objects
        {
            throw new InvalidOperationException($"Cannot add {a.currency} and {b.currency}.");
        }
        return new Money(a.cents + b.cents, a.currency);
    }

    public string Format() => $"{cents / 100}.{cents % 100:D2} {currency}";
}
