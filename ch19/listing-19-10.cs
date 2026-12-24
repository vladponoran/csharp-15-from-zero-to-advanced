// Listing 19.10: an immutable value: a readonly struct
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Money price = new Money(19.99m, "EUR");
Money shipping = new Money(4.50m, "EUR");
Money total = price.Add(shipping);            // a new value; price is unchanged
Money discounted = total.Multiply(0.9m);
Console.WriteLine($"{price} + {shipping} = {total}, after 10% off: {discounted}");

Money[] parts = total.Split(3);
Console.WriteLine($"split in 3: {parts[0]}, {parts[1]}, {parts[2]}");

Money corrected = new Money(0m, "EUR") { Amount = 18.99m };   // init: only while creating
Console.WriteLine($"corrected: {corrected}");

try
{
    Money mixed = price.Add(new Money(1m, "USD"));
}
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);
}

Money nothing = default;
Console.WriteLine($"default: '{nothing}'");

Week week = new Week([8, 7, 9, 6, 8, 0, 0]);
week.Hours[5] = 4;                            // readonly field, mutable array
Console.WriteLine($"week total: {week.Total()}");

readonly struct Money
{
    public decimal Amount { get; init; }
    public string Currency { get; init; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public Money Add(Money other)
    {
        if (other.Currency != Currency)
        {
            throw new InvalidOperationException($"Cannot add {other.Currency} to {Currency}.");
        }
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Multiply(decimal factor) => new Money(Math.Round(Amount * factor, 2), Currency);

    public Money[] Split(int ways)
    {
        decimal share = Math.Floor(Amount / ways * 100) / 100;
        Money[] result = new Money[ways];
        for (int i = 0; i < ways; i++)
        {
            result[i] = new Money(share, Currency);
        }
        decimal rest = Amount - share * ways;   // the cents left over go to the first part
        result[0] = new Money(share + rest, Currency);
        return result;
    }

    public override string ToString() => $"{Amount:0.00} {Currency}";
}

readonly struct Week(int[] hours)
{
    public readonly int[] Hours = hours;

    public int Total()
    {
        int sum = 0;
        foreach (int h in Hours)
        {
            sum += h;
        }
        return sum;
    }
}
